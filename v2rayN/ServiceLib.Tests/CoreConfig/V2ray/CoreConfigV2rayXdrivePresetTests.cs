namespace ServiceLib.Tests.CoreConfig.V2ray;

/// <summary>
/// Preset tuning injected into streamSettings.xdriveSettings for the fork's storage providers.
/// Ported from the pre-split CoreConfigV2rayServiceTests when upstream deleted that file.
/// </summary>
public class CoreConfigV2rayXdrivePresetTests : CoreConfigV2rayServiceTestsBase
{
    private static ProfileItem CreateXdriveNode(string indexId, string remarks, string address, int port,
        TransportExtraItem transportExtra)
    {
        var node = new ProfileItem
        {
            IndexId = indexId,
            ConfigType = EConfigType.VLESS,
            CoreType = ECoreType.Xray,
            Remarks = remarks,
            Address = address,
            Port = port,
            Password = Guid.NewGuid().ToString(),
            Network = nameof(ETransport.xdrive),
        };
        node.SetProtocolExtra(new ProtocolExtraItem { VlessEncryption = Global.None });
        node.SetTransportExtra(transportExtra);
        return node;
    }

    private static async Task<JsonNode> GenerateXdriveSettings(ProfileItem node)
    {
        var config = CoreConfigTestFactory.CreateConfig(ECoreType.Xray);
        CoreConfigTestFactory.BindAppManagerConfig(config);

        var context = CoreConfigTestFactory.CreateContext(config, node, ECoreType.Xray);
        var result = new CoreConfigV2rayService(context).GenerateClientConfigContent();

        await result.Success.Should().BeTrue();
        var generatedConfig = JsonNode.Parse(result.Data!.ToString()!)!;
        var proxy = generatedConfig["outbounds"]!.AsArray()
            .First(outbound => outbound!["tag"]!.GetValue<string>() == Global.ProxyTag)!;
        return proxy["streamSettings"]!["xdriveSettings"]!;
    }

    [Test]
    public async Task GenerateClientConfigContent_WhenXdriveOneDriveWithDefaultParameters_ShouldInjectBalancedTemplateAndSecrets()
    {
        var node = CreateXdriveNode("node-xdrive-onedrive-default", "xdrive-onedrive-default",
            "graph.microsoft.com", 443, new TransportExtraItem
            {
                XdriveService = "onedrive",
                XdriveRemoteFolder = "xray_sync",
                XdriveSecrets = "mock_refresh_token_only",
            });

        var xdriveSettings = await GenerateXdriveSettings(node);

        await xdriveSettings["service"]!.GetValue<string>().Should().BeEqualTo("template");
        await xdriveSettings["segmentBytes"]!.GetValue<int>().Should().BeEqualTo(1048576);
        await xdriveSettings["flushIntervalMs"]!.GetValue<int>().Should().BeEqualTo(100);
        await xdriveSettings["pollIntervalMs"]!.GetValue<int>().Should().BeEqualTo(1500);
        await xdriveSettings["maxPollIntervalMs"]!.GetValue<int>().Should().BeEqualTo(15000);
        await xdriveSettings["eagerWindowMs"]!.GetValue<int>().Should().BeEqualTo(5000);
        await xdriveSettings["concurrency"]!.GetValue<int>().Should().BeEqualTo(2);
        await xdriveSettings["holeTimeoutMs"]!.GetValue<int>().Should().BeEqualTo(60000);

        var secrets = xdriveSettings["secrets"]!.AsArray();
        await secrets.Count.Should().BeEqualTo(3);
        await secrets[0]!.GetValue<string>().Should().BeEqualTo(Global.OneDriveDefaultClientId);
        await secrets[1]!.GetValue<string>().Should().BeEqualTo(Global.OneDriveDefaultClientSecret);
        await secrets[2]!.GetValue<string>().Should().BeEqualTo("mock_refresh_token_only");
    }

    [Test]
    public async Task GenerateClientConfigContent_WhenXdriveBackblazeB2_ShouldInjectOption2Parameters()
    {
        var node = CreateXdriveNode("node-xdrive-b2-option2", "xdrive-b2-option2",
            "s3.us-east-005.backblazeb2.com", 443, new TransportExtraItem
            {
                XdriveService = "s3",
                XdriveS3Endpoint = "https://s3.us-east-005.backblazeb2.com",
                XdriveS3Bucket = "1testYosh",
                XdriveRemoteFolder = "aegis-xdrive",
                XdriveSecrets = "key_id,app_key",
            });

        var xdriveSettings = await GenerateXdriveSettings(node);

        await xdriveSettings["segmentBytes"]!.GetValue<int>().Should().BeEqualTo(524288);
        await xdriveSettings["flushIntervalMs"]!.GetValue<int>().Should().BeEqualTo(100);
        await xdriveSettings["pollIntervalMs"]!.GetValue<int>().Should().BeEqualTo(500);
        await xdriveSettings["maxPollIntervalMs"]!.GetValue<int>().Should().BeEqualTo(3000);
        await xdriveSettings["eagerWindowMs"]!.GetValue<int>().Should().BeEqualTo(1500);
        await xdriveSettings["concurrency"]!.GetValue<int>().Should().BeEqualTo(4);
    }

    [Test]
    public async Task GenerateClientConfigContent_WhenXdrive4Everland_ShouldInjectTunedParameters()
    {
        var node = CreateXdriveNode("node-xdrive-4everland", "xdrive-4everland",
            "127.0.0.1", 28419, new TransportExtraItem
            {
                XdriveService = "s3",
                XdriveS3Endpoint = "https://endpoint.4everland.co",
                XdriveS3Bucket = "andomakoto",
                XdriveRemoteFolder = "tunnel",
                XdriveSecrets = "test_ak,test_sk",
            });

        var xdriveSettings = await GenerateXdriveSettings(node);

        await xdriveSettings["service"]!.GetValue<string>().Should().BeEqualTo("s3");
        await xdriveSettings["segmentBytes"]!.GetValue<int>().Should().BeEqualTo(524288);
        await xdriveSettings["flushIntervalMs"]!.GetValue<int>().Should().BeEqualTo(30);
        await xdriveSettings["pollIntervalMs"]!.GetValue<int>().Should().BeEqualTo(40);
        await xdriveSettings["maxPollIntervalMs"]!.GetValue<int>().Should().BeEqualTo(400);
        await xdriveSettings["eagerWindowMs"]!.GetValue<int>().Should().BeEqualTo(1500);
        await xdriveSettings["concurrency"]!.GetValue<int>().Should().BeEqualTo(16);
    }

    [Test]
    public async Task GenerateClientConfigContent_WhenXdriveCloudflareR2_ShouldInjectTunedParameters()
    {
        var node = CreateXdriveNode("node-xdrive-r2", "xdrive-r2",
            "127.0.0.1", 42831, new TransportExtraItem
            {
                XdriveService = "s3",
                XdriveS3Endpoint = "https://a5be0a9d14aa44e51692d81782d83fe6.r2.cloudflarestorage.com",
                XdriveS3Bucket = "my2",
                XdriveRemoteFolder = "aegis-xdrive",
                XdriveSecrets = "test_ak,test_sk",
            });

        var xdriveSettings = await GenerateXdriveSettings(node);

        await xdriveSettings["service"]!.GetValue<string>().Should().BeEqualTo("s3");
        await xdriveSettings["segmentBytes"]!.GetValue<int>().Should().BeEqualTo(524288);
        await xdriveSettings["flushIntervalMs"]!.GetValue<int>().Should().BeEqualTo(30);
        await xdriveSettings["pollIntervalMs"]!.GetValue<int>().Should().BeEqualTo(50);
        await xdriveSettings["maxPollIntervalMs"]!.GetValue<int>().Should().BeEqualTo(4000);
        await xdriveSettings["eagerWindowMs"]!.GetValue<int>().Should().BeEqualTo(3000);
        await xdriveSettings["concurrency"]!.GetValue<int>().Should().BeEqualTo(16);
    }
}
