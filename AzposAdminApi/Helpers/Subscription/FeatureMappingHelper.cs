using System.Reflection;
using AzposAdminApi.Constants.Subscription;
using AzposAdminApi.Dtos.Subscription;

namespace AzposAdminApi.Helpers.Subscription
{
    public static class FeatureMappingHelper
    {
        public static List<SubscriptionFeatureDto> GetAllFeatures()
        {
            var type = typeof(FeatureConstant);

            FieldInfo[] fieldInfos = type.GetFields(BindingFlags.Public |
            BindingFlags.Static | BindingFlags.FlattenHierarchy);

            List<FieldInfo> listFields = fieldInfos.Where(fi => fi.IsLiteral && !fi.IsInitOnly).ToList();

            List<SubscriptionFeatureDto> listFeatures = new();

            foreach (FieldInfo item in listFields)
            {
                string? itemValue = item.GetValue(null)?.ToString();

                if (itemValue != null)
                {
                    var moduls = itemValue.Split('_');

                    if (moduls != null && moduls.Count() == 2)
                    {
                        SubscriptionFeatureDto modulDto = new SubscriptionFeatureDto(moduls[0], moduls[1], item.Name);
                        listFeatures.Add(modulDto);
                    }
                }

            }

            return listFeatures;
        }
    }
}