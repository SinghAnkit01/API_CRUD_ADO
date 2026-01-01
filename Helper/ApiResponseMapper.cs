using Microsoft.AspNetCore.Mvc;

public static class ApiResponseMapper
{
    public static IActionResult Map(ControllerBase controller, string message)
    {
        if (message.StartsWith("SUCCESS"))
            return controller.Ok(new { message });

        if (message.Contains("not found"))
            return controller.NotFound(new { message });

        if (message.StartsWith("ERROR"))
            return controller.BadRequest(new { message });

        return controller.StatusCode(500, new { message });
    }
}
