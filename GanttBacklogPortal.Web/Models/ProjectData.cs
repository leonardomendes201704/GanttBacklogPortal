using System.Text.Json.Serialization;

namespace GanttBacklogPortal.Web.Models;

public sealed class ProjectData
{
    [JsonPropertyName("project")]
    public Project Project { get; set; } = new();

    [JsonPropertyName("tasks")]
    public List<ProjectTask> Tasks { get; set; } = [];
}

public sealed class Project
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("start")]
    public string Start { get; set; } = string.Empty;

    [JsonPropertyName("end")]
    public string End { get; set; } = string.Empty;

    [JsonPropertyName("manager")]
    public string Manager { get; set; } = string.Empty;

    [JsonPropertyName("objective")]
    public string Objective { get; set; } = string.Empty;
}

public sealed class ProjectTask
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("start")]
    public string Start { get; set; } = string.Empty;

    [JsonPropertyName("end")]
    public string End { get; set; } = string.Empty;

    [JsonPropertyName("progress")]
    public int Progress { get; set; }

    [JsonPropertyName("dependencies")]
    public string Dependencies { get; set; } = string.Empty;

    [JsonPropertyName("squad")]
    public string Squad { get; set; } = string.Empty;

    [JsonPropertyName("owner")]
    public string Owner { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("priority")]
    public string Priority { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("custom_class")]
    public string CustomClass { get; set; } = string.Empty;
}
