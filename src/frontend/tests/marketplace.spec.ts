import { test, expect } from "@playwright/test";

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

  await page.getByRole("main").getByRole("link", { name: "Eligible Spices" }).click();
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
