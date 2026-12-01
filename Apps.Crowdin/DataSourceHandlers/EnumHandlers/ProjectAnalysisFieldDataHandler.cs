using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Crowdin.DataSourceHandlers.EnumHandlers;

public class ProjectAnalysisFieldDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData()
    {
        return
        [
            new DataSourceItem("files", "files"),
            new DataSourceItem("weightedUnits", "weightedUnits"),
            new DataSourceItem("statistics", "statistics"),
            new DataSourceItem("translationCosts", "translationCosts"),
            new DataSourceItem("translationRates", "translationRates"),
            new DataSourceItem("detailedWeightedUnits", "detailedWeightedUnits"),
            new DataSourceItem("savings", "savings"),
            new DataSourceItem("approvalRate", "approvalRate"),
            new DataSourceItem("approvalCosts", "approvalCosts"),
            new DataSourceItem("generatedAt", "generatedAt"),
        ];
    }
}