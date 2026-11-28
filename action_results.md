# Action Results

## What are Action Results?

Action Results determine the type of HTTP response returned by a handler.

Instead of always displaying the current page, you may want to redirect a user, return JSON, display an error or return a file.

```csharp
using Microsoft.AspNetCore.Mvc;
```

## Common Action Results

| Result | Purpose | Typical HTTP status |
| --- | --- | --- |
| `Page()` | Display current page | 200 |
| `RedirectToPage()` | Redirect to another page | 302 |
| `Redirect()` | Redirect to a URL | 302 |
| `NotFound()` | Resource not found | 404 |
| `BadRequest()` | Invalid request | 400 |
| `Unauthorized()` | Authentication required | 401 |
| `Forbid()` | Access denied | 403 or auth-specific response |
| `JsonResult` | Return JSON data | 200 |
| `Content()` | Return text content | 200 |

##  Returning the Current Page

```csharp
public IActionResult OnGet()
{
    return Page();
}
```

##  Redirecting to Another Page

```csharp
public IActionResult OnPost()
{
    return RedirectToPage("/Index");
}
```

##  Returning JSON

```csharp
public IActionResult OnGet()
{
    return new JsonResult(new
    {
        Name = "John",
        Course = "Computer Science"
    });
}
```

**Response:**

```json
{
    "name": "John",
    "course": "Computer Science"
}
```

## Returning NotFound

```csharp
public IActionResult OnGet(int id)
{
    if (id <= 0)
    {
        return NotFound();
    }

    return Page();
}
```

This is useful when a requested product, student or movie does not exist.
