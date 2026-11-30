public static class PlayAnalyzer
{
    public static string AnalyzeOnField(int shirtNum)
    {
        string description;

        switch (shirtNum)
        {
            case 1:
                description = "goalie";
                break;
            case 2:
                description = "left back";
                break;
            case 3:
            case 4:
                description = "center back";
                break;
            case 5:
                description = "right back";
                break;
            case 6:
            case 7:
            case 8:
                description = "midfielder";
                break;
            case 9:
                description = "left wing";
                break;
            case 10:
                description = "striker";
                break;
            case 11:
                description = "right wing";
                break;
            default:
                description = "UNKNOWN";
                break;
        }

        return description;
    }

    public static string AnalyzeOffField(object report)
    {
        string description;

        switch (report)
        {
            case int:
                description = $"There are {report} supporters at the match.";
                break;
            case string:
                description = report.ToString() ?? string.Empty;
                break;
            case Foul foul:
                description = foul.GetDescription();
                break;
            case Injury injury:
                description = $"Oh no! {injury.GetDescription()} Medics are on the field.";
                break;
            case Incident incident:
                description = incident.GetDescription();
                break;
            case Manager manager when manager.Club is not null:
                description = $"{manager.Name} ({manager.Club})";
                break;
            case Manager manager when manager.Club is null:
                description = $"{manager.Name}";
                break;
            default:
                description = string.Empty;
                break;
        }

        return description;
    }
}