using DKNet.Fw.Extensions.TypeExtractors;

// ReSharper disable once CheckNamespace
namespace Microsoft.AspNetCore.Builder;

[ExcludeFromCodeCoverage]
internal static class EndpointConfig
{
    extension(WebApplication app)
    {
        private RouteGroupBuilder CreateGroup(
            IEndpointConfig config)
        {
            //var path = $"/v{{version:apiVersion}}{config.GroupEndpoint}";
            var displayName = $"{config.GroupEndpoint}/v{config.Version}";

            var group = app.MapGroup(displayName)
                //Swagger config
                .WithDisplayName(displayName)
                .WithGroupName($"v{config.Version}")
                .WithTags(string.IsNullOrEmpty(config.Tag) ? "Root" : config.Tag);

            return group;
        }

        public List<RouteGroupBuilder> UseEndpointConfigs()
        {
            var groupList = new List<RouteGroupBuilder>();
            var configs = typeof(EndpointConfig).Assembly.Extract().NotGeneric().NotAbstract().Classes()
                .IsInstanceOf<IEndpointConfig>();
            var configInstances = configs.Select(c => (IEndpointConfig)Activator.CreateInstance(c)!).ToList();

            foreach (var instance in configInstances)
            {
                var group = app.CreateGroup( instance);
                instance.Map(group);
                groupList.Add(group);
            }

            return groupList;
        }
    }
}