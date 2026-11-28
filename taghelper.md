# Common Tag Helpers

| Tag Helper | Purpose |
| --- | --- |
| `asp-page` | Link to a Razor Page |
| `asp-route-id` | Supply an ID route value |
| `asp-for` | Associate an input with a model property |
| `asp-page-handler` | Target a named handler |
| `asp-validation-for` | Display property validation errors |
| `asp-validation-summary` | Display validation summary |
| `asp-items` | Generate select options |
| `asp-append-version` | Version static resources |

## 1. Anchor Tag Helper

Use `asp-page` to generate a link to a Razor Page.

```html
<a asp-page="/Movies/Index">
    View Movies
</a>
```

This generates a link to the Movies index page.

## 2. Passing Route Parameters

Use `asp-route-id` to pass an ID to a Razor Page.

```html
<a asp-page="/Movies/Details"
   asp-route-id="5">
    View Details
</a>
```

This generates a link to the details page with an ID of `5`. The exact URL depends on the page's route template.

## 3. Link Tag Helper: Static Resource Versioning

Use `asp-append-version="true"` to append a content-based version to a local static resource URL.

```html
<link rel="stylesheet"
      href="~/css/site.css"
      asp-append-version="true" />
```

When the CSS file changes, its version changes, helping browsers fetch the updated file instead of using an outdated cached copy.
