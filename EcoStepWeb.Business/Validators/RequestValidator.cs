using EcoStepWeb.Business.Dtos;
using System.Globalization;

namespace EcoStepWeb.Business.Validators;

public static class RequestValidator
{
    public static string? Validate(RegisterRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName) ||
            string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Password))
            return "All inputs must have data.";

        if (dto.Password.Length < 7)
            return "Password must have at least 7 characters.";

        return null;
    }

    public static string? Validate(UpdateUserRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirstName) ||
            string.IsNullOrWhiteSpace(dto.LastName))
        {
            return "All inputs must have data.";
        }

        return null;
    }

    public static string? Validate(ChangePasswordRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.OldPassword) ||
            string.IsNullOrWhiteSpace(dto.NewPassword))
            return "All inputs must have data.";

        if (dto.NewPassword.Length < 7)
            return "New password must have at least 7 characters.";

        return null;
    }

    public static string? Validate(ActivityDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return "Title is required.";

        if (dto.EndingDateTime < dto.StartingDateTime)
            return "Activity starting date cant happen after ending date.";

        if (dto.PointsForParticipation < 0)
            return "Points must be 0 or above.";

        return null;
    }

    public static string? Validate(PointsEntryDto request)
    {
        if (request.Source != "Steps" && request.Source != "Activity")
            return "Source is not valid.";

        if (string.IsNullOrWhiteSpace(request.UniqueKey))
            return "Unique key is required.";

        if (request.Points < 0)
            return "Points cannot be negative.";

        return null;
    }

    public static string? ValidateCode(string code)
    {
        if (code?.Length != 8)
            return "Activation code must have 8 characters.";

        return null;
    }

    public static string? ValidatePageNumber(int pagenumber)
    {
        if (pagenumber < 1)
            return "Activation code must have 8 characters.";

        return null;
    }
}