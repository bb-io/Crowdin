using Apps.Crowdin.DataSourceHandlers.EnumHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;

namespace Apps.Crowdin.Models.Request.Project;

public class ExportProjectAnalysisRequest
{
    [Display("Excluded fields", Description = "Exclude these fields from the raw analysis values")] 
    [StaticDataSource(typeof(ProjectAnalysisFieldDataHandler))]
    public List<string>? ExcludedFields { get; set; }
}