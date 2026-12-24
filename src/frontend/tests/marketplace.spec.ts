import { test, expect } from "@playwright/test";

const supplierName = process.env.E2E_SUPPLIER ?? "Demo Spices (Fictional)";

test("marketplace, supplier directory and saved pages render for anonymous users", async ({ page }) => {
  await page.goto("/marketplace");
  await expect(page.getByRole("heading", { name: "Marketplace", level: 1 })).toBeVisible();
  await expect(page.getByRole("form", { name: "Listing filters" })).toBeVisible();

  await page.goto("/marketplace/suppliers");
  await expect(page.getByRole("heading", { name: "Supplier directory" })).toBeVisible();

  await page.goto("/marketplace/saved");
  await expect(page.getByRole("main").getByRole("link", { name: "sign in" })).toBeVisible();
});

// Needs a running API with at least two published listings and a user account.
test("search, compare, save and shortlist against a seeded API", async ({ page }) => {
  const email = process.env.E2E_EMAIL;
  const password = process.env.E2E_PASSWORD;
  test.skip(!email || !password, "Set E2E_EMAIL and E2E_PASSWORD to run the seeded marketplace flow.");
  const errors: string[] = [];
  page.on("pageerror", error => errors.push(error.message));

  await page.goto("/login");
  await page.getByLabel(/email/i).fill(email!);
  await page.getByLabel(/^password/i).fill(password!);
  await page.getByRole("button", { name: /sign in/i }).click();
  await expect(page).toHaveURL(/\/dashboard/);

  await page.goto("/marketplace");
  const results = page.getByRole("region", { name: "Search results" });
  await expect(results.getByRole("article").first()).toBeVisible();

  await page.getByLabel("Keyword").fill("haldi");
  await page.getByLabel("Sort by").selectOption("newest");
  await page.getByRole("button", { name: "Search", exact: true }).click();
  await expect(page).toHaveURL(/q=haldi/);
  await expect(results.getByRole("article").first()).toBeVisible();

  await results.getByRole("checkbox", { name: "Compare" }).nth(0).check();
  await results.getByRole("checkbox", { name: "Compare" }).nth(1).check();
  await page.screenshot({ path: "../../documents/designs/implementation/marketplace-search.png" });

  await results.getByRole("button", { name: "Save", exact: true }).first().click();
  await expect(page.getByRole("status").filter({ hasText: "Saved" })).toBeVisible();
  const searchName = `Haldi ${Date.now()}`;
  await page.getByLabel("Saved search name").fill(searchName);
  await page.getByRole("button", { name: "Save search" }).click();
  await expect(page.getByRole("status").filter({ hasText: "Search saved." })).toBeVisible();

  await results.getByRole("link", { name: "Compare", exact: true }).click();
  await expect(page.getByRole("table")).toBeVisible();
  await page.screenshot({ path: "../../documents/designs/implementation/marketplace-compare.png" });

  await page.goto("/marketplace/saved");
  await expect(page.getByRole("link", { name: searchName })).toBeVisible();
  const shortlist = `Spices ${Date.now()}`;
  await page.getByLabel("Shortlist name").fill(shortlist);
  await page.getByRole("button", { name: "Create shortlist" }).click();
  await expect(page.getByRole("heading", { name: shortlist })).toBeVisible();

  await page.goto("/marketplace");
  await results.getByRole("article").first().getByRole("heading").getByRole("link").click();
  await expect(page.getByRole("heading", { name: "Pricing" })).toBeVisible();
  await page.getByLabel("Add to shortlist").selectOption({ label: shortlist });
  await expect(page.getByRole("status").filter({ hasText: "Added to shortlist." })).toBeVisible();
  await page.screenshot({ path: "../../documents/designs/implementation/marketplace-listing.png", fullPage: true });

  await page.getByRole("main").getByRole("link", { name: supplierName, exact: true }).click();
  await page.getByRole("button", { name: "Save supplier" }).click();
  await expect(page.getByRole("status").filter({ hasText: "Supplier saved." })).toBeVisible();

  await page.getByRole("searchbox", { name: "Global search" }).fill("turmeric");
  await page.keyboard.press("Enter");
  await expect(page.getByRole("search").getByRole("link").first()).toBeVisible();

  await page.goto("/marketplace/saved");
  await expect(page.getByRole("heading", { name: "Saved items" })).toBeVisible();
  await expect(page.getByRole("button", { name: "Remove" }).first()).toBeVisible();
  await page.screenshot({ path: "../../documents/designs/implementation/marketplace-saved.png", fullPage: true });
  expect(errors).toEqual([]);
});

const viewports = { desktop: { width: 1440, height: 900 }, tablet: { width: 820, height: 1180 }, mobile: { width: 390, height: 844 } };

for (const [name, viewport] of Object.entries(viewports)) {
  for (const theme of ["light", "dark"]) {
    test(`marketplace fits ${name} in ${theme} theme`, async ({ page }) => {
      await page.setViewportSize(viewport);
      await page.addInitScript(value => window.localStorage.setItem("agritrade-theme", value), theme);
      for (const path of ["/marketplace", "/marketplace/suppliers", "/marketplace/saved"]) {
        await page.goto(path);
        await expect(page.getByRole("heading", { level: 1 })).toBeVisible();
        await expect(page.getByText(/Loading|Checking your session/)).toHaveCount(0);
        const overflow = await page.evaluate(() => document.documentElement.scrollWidth - window.innerWidth);
        expect(overflow, `${path} scrolls horizontally`).toBeLessThanOrEqual(0);
      }
      await page.goto("/marketplace");
      await expect(page.getByRole("region", { name: "Search results" }).getByRole("article").or(page.getByText("No listings match")).first()).toBeVisible();
      if (theme === "dark") await expect(page.locator("html")).toHaveAttribute("data-theme", "dark");
      await page.screenshot({ path: `../../documents/designs/implementation/marketplace-${name}-${theme}.png` });
    });
  }
}

test("filter controls are labelled and work from the keyboard", async ({ page }) => {
  await page.goto("/marketplace");
  const form = page.getByRole("form", { name: "Listing filters" });
  await form.getByText("Product specifications").click();
  await expect(form.getByLabel("Curcumin content (%) minimum").or(form.getByText("No specification filters are defined."))).toBeVisible();
  await form.getByText("Publication and update dates").click();
  for (const control of await form.locator("input:not([type=hidden]), select").all()) {
    await expect(control).toHaveAccessibleName(/.+/);
  }
  await form.getByLabel("Keyword").focus();
  await page.keyboard.type("turmeric");
  await page.keyboard.press("Tab");
  await expect(form.getByLabel(/^Category/)).toBeFocused();
  await page.keyboard.press("Shift+Tab");
  await page.keyboard.press("Enter");
  await expect(page).toHaveURL(/q=turmeric/);
});

test("search shows loading, empty and error states", async ({ page }) => {
  let release = () => {};
  const held = new Promise<void>(resolve => { release = resolve; });
  await page.route("**/api/v1/marketplace/listings?*", async route => { await held; await route.continue(); });
  await page.goto("/marketplace?q=no-such-product-zzz");
  await expect(page.getByText("Loading listings")).toBeVisible();
  release();
  await expect(page.getByText("No listings match these filters.")).toBeVisible();

  await page.unroute("**/api/v1/marketplace/listings?*");
  await page.route("**/api/v1/marketplace/listings?*", route => route.abort());
  await page.goto("/marketplace?q=turmeric");
  await expect(page.getByRole("button", { name: "Try again" })).toBeVisible();
});

test.describe("with fictional demonstration data", () => {
  test.skip(!process.env.E2E_EMAIL || !process.env.E2E_PASSWORD, "Needs the seeded demonstration API.");
  const results = (page: import("@playwright/test").Page) => page.getByRole("region", { name: "Search results" });

  test("specification, market, quantity and date filters reach the API", async ({ page }) => {
    await page.goto("/marketplace");
    const form = page.getByRole("form", { name: "Listing filters" });
    await form.getByText("Product specifications").click();
    await form.getByLabel("Curcumin content (%) minimum").fill("4");
    await form.getByLabel(/^Target market/).selectOption("IN");
    await form.getByLabel(/^Unit/).selectOption({ label: "KG" });
    await form.getByLabel(/^Order quantity/).fill("150");
    await form.getByLabel("Processing method").fill("Sun dried");
    await page.getByRole("button", { name: "Search", exact: true }).click();
    await expect(page).toHaveURL(/spec=CURCUMIN_PCT/);
    await expect(results(page).getByRole("article")).toHaveCount(1);
    await expect(results(page).getByRole("article")).toContainText("in stock");
    await expect(results(page).getByRole("article")).toContainText("Demonstration data");
    await expect(form.getByLabel("Curcumin content (%) minimum")).toHaveValue("4");

    await form.getByLabel("Curcumin content (%) minimum").fill("9");
    await page.getByRole("button", { name: "Search", exact: true }).click();
    await expect(page.getByText("No listings match these filters.")).toBeVisible();
  });

  test("Load more appends the next cursor page", async ({ page }) => {
    await page.route("**/api/v1/marketplace/listings?*", route => {
      const url = new URL(route.request().url());
      url.searchParams.set("pageSize", "1");
      return route.continue({ url: url.toString() });
    });
    await page.goto("/marketplace?sort=newest");
    await expect(results(page).getByRole("article")).toHaveCount(1);
    await page.getByRole("button", { name: "Load more" }).click();
    await expect(results(page).getByRole("article")).toHaveCount(2);
    const titles = await results(page).getByRole("article").getByRole("heading").allTextContents();
    expect(new Set(titles).size).toBe(2);
    await expect(page.getByRole("button", { name: "Load more" })).toHaveCount(0);
  });

  test("a saved supplier persists across reloads and is private to the account", async ({ page, browser }) => {
    await page.goto("/login");
    await page.getByLabel(/email/i).fill(process.env.E2E_EMAIL!);
    await page.getByLabel(/^password/i).fill(process.env.E2E_PASSWORD!);
    await page.getByRole("button", { name: /sign in/i }).click();
    await expect(page).toHaveURL(/\/dashboard/);

    await page.goto("/marketplace/suppliers");
    await page.getByRole("link", { name: supplierName, exact: true }).click();
    await expect(page.getByRole("main")).toContainText("Demonstration data");
    await page.getByRole("button", { name: "Save supplier" }).click();
    await expect(page.getByRole("status").filter({ hasText: "Supplier saved." })).toBeVisible();
    await page.goto("/marketplace/saved");
    await expect(page.getByRole("main").getByRole("link", { name: supplierName, exact: true })).toBeVisible();
    await page.reload();
    await expect(page.getByRole("main").getByRole("link", { name: supplierName, exact: true })).toBeVisible();

    const anonymous = await browser.newContext();
    const other = await anonymous.newPage();
    await other.goto("/marketplace/saved");
    await expect(other.getByRole("main").getByRole("link", { name: "sign in" })).toBeVisible();
    await expect(other.getByRole("link", { name: supplierName, exact: true })).toHaveCount(0);
    await anonymous.close();
  });
});
