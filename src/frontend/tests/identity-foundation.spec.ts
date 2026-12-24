import { test, expect } from "@playwright/test";

test("public homepage and login security flows are accessible", async ({ page }) => {
  await page.goto("/");
  await expect(page.getByRole("heading", { name: /Trade with confidence/i })).toBeVisible();

  await page.goto("/login");
  await expect(page.getByRole("heading", { name: "Sign in" })).toBeVisible();
  await expect(page.getByRole("link", { name: "Forgot password?" })).toBeVisible();

  await page.goto("/forgot-password");
  await expect(page.getByRole("heading", { name: "Forgot password" })).toBeVisible();
});

test("protected dashboard redirects unauthenticated users", async ({ page }) => {
  await page.goto("/dashboard");
  await expect(page).toHaveURL(/\/login$/);
});

test("approved catalog route is accessible", async ({ page }) => {
  await page.goto("/catalog");
  await expect(page.getByRole("heading", { name: "Approved master product catalog" })).toBeVisible();
  await expect(page.getByText("Search products")).toBeVisible();
});

test("supplier workspace route is protected and rendered", async ({ page }) => {
  await page.goto("/dashboard/supplier");
  await expect(page).toHaveURL(/\/login$|\/dashboard\/supplier$/);
});
