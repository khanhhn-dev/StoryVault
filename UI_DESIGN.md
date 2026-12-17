# StoryVault UI Design

## Purpose

StoryVault is a Vietnamese manga and comic collection tracker for collectors, primarily using mobile devices. The interface should feel clear, practical, and compact.

## Technology

- ASP.NET Core MVC
- Razor `.cshtml` views
- Bootstrap is available for layout utilities
- Shared styling in `StoryVault/wwwroot/css/site.css`
- No React, SPA framework, or separate frontend build

## Language

- Use Vietnamese for visible UI text.
- Use Vietnamese labels for navigation, actions, headings, placeholders, and empty states.
- Keep technical or system messages in the application's existing format unless they are shown directly to users.

## Layout

- Use `_Layout.cshtml` as the shared shell.
- Main content width is limited to 1120px.
- Use 16px horizontal padding on mobile and 28px vertical content padding.
- Keep footer content simple and centered.
- Set the document language to Vietnamese.

## Navigation

- Brand name: "Tủ truyện".
- Primary links: "Trang chủ" and "Bộ truyện".
- Signed-in normal users: "Tủ của tôi", account email, and "Đăng xuất".
- Admin users: "Quản trị", account email, and "Đăng xuất".
- Signed-out users: "Đăng ký" and "Đăng nhập".
- Collapse navigation into an accessible mobile menu below 768px.

## Color

The shared palette is:

- Ink: `#1f2933`
- Muted text: `#68737d`
- Border and divider: `#dfe5ea`
- Surface: `#ffffff`
- Soft background: `#f4f7f8`
- Primary: `#b44d3a`
- Primary hover: `#913929`
- Secondary: `#dce8e5`
- Danger: `#a33a34`

Primary terracotta communicates the main action. Secondary sage is used for supportive actions. Do not introduce additional colors for routine controls.

## Typography

- Use the system font stack:
  `system-ui, -apple-system, "Segoe UI", sans-serif`
- Use 16px base text.
- Headings use a tight line height and slightly negative letter spacing.
- The eyebrow label is uppercase, small, bold, and primary-colored.
- Metadata uses the muted text color.

## Components

### Buttons

- Minimum interactive height: 44px.
- Use 8px border radius.
- Use `.button-primary` for the main action.
- Use `.button-secondary` for supportive actions.
- Use `.text-action` for compact edit or delete actions.
- Use `.text-danger` for destructive text actions.

### Cards

- Use 14px border radius.
- Use a 1px divider border.
- Use a subtle shadow: `0 8px 24px rgba(31,41,51,.04)`.
- Series cards use a responsive grid.
- Volume cards use image/placeholder cover areas and a details section.

### Forms

- Use clear Vietnamese labels.
- Keep form fields at least 44px high.
- Use 8px border radius and the shared border color.
- Show validation summaries and field errors using the danger color.
- Add autocomplete hints where relevant.

### Search

- Use a visible search label, but visually hide it when a placeholder is sufficient.
- The search input must fill the available width.
- Use a 44px search button.
- Stack the input and button on mobile.

### Tables

- Wrap data tables in a horizontal-scroll container.
- Use the soft background for table headers.
- Keep 12px table cell padding.
- Use mobile-friendly cards or scrollable tables instead of forcing desktop columns.

### Empty states

- Use a dashed border and centered text.
- Explain that no result matched and suggest changing the search.
- Provide a clear "Xóa bộ lọc" action when a search is active.

## Responsive behavior

- One-column layouts below 768px.
- Two-column volume grids from 768px to 420px, then one column below 420px.
- Series cards use a one-column mobile layout.
- Navigation items use full width on mobile.
- Primary and secondary actions should remain touch-friendly.
- Avoid hiding essential information in hover-only states.

## Accessibility

- Use semantic HTML and Razor Tag Helpers.
- Set visible `aria-label` values for menu and icon controls.
- Keep visible keyboard focus using a 3px terracotta focus ring.
- Use labels or `aria-label` text for every control.
- Do not rely on color alone for status or validation.
- Keep touch targets at least 44px where possible.
