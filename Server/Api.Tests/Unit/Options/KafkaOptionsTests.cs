// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using Gaeco.MapViewer.Api.Options;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Shouldly;

namespace Gaeco.MapViewer.Api.Tests.Unit.Options;

public class KafkaOptionsTests
{
    private static IConfiguration Configuration(string? clientId = "app-map-viewer") =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Kafka:Address"] = "gaeco-broker:29092",
            ["Kafka:TokenEndpoint"] = "http://keycloak/realms/gaeco/protocol/openid-connect/token",
            [AppClient.IdKey] = clientId,
            [AppClient.SecretKey] = "secret",
        }).Build();

    [Fact]
    public void From_Should_TakeTheClientOfTheService()
    {
        var options = KafkaOptions.From(Configuration());

        options.ClientId.ShouldBe("app-map-viewer");
        options.ClientSecret.ShouldBe("secret");
        options.Address.ShouldBe("gaeco-broker:29092");
    }

    [Fact]
    public void From_Should_Fail_WithoutTheClient()
    {
        Should.Throw<InvalidOperationException>(() => KafkaOptions.From(Configuration(clientId: null)))
            .Message.ShouldContain(AppClient.IdKey);
    }

    [Fact]
    public void ConsumerGroup_Should_StartWithTheClientId_As_TheBrokerAllowsOnlyThose()
    {
        KafkaOptions.From(Configuration()).ConsumerGroup("graph").ShouldBe("app-map-viewer.graph");
    }

    [Fact]
    public void ApplyLogin_Should_LogInWithTheServiceAccountAndTheScopeKafka()
    {
        var config = new ConsumerConfig();

        KafkaOptions.From(Configuration()).ApplyLogin(config);

        config.SecurityProtocol.ShouldBe(SecurityProtocol.SaslPlaintext);
        config.SaslMechanism.ShouldBe(SaslMechanism.OAuthBearer);
        config.SaslOauthbearerMethod.ShouldBe(SaslOauthbearerMethod.Oidc);
        config.SaslOauthbearerClientId.ShouldBe("app-map-viewer");
        config.SaslOauthbearerClientSecret.ShouldBe("secret");
        config.SaslOauthbearerScope.ShouldBe("kafka");
        config.SaslOauthbearerTokenEndpointUrl.ShouldBe("http://keycloak/realms/gaeco/protocol/openid-connect/token");
    }
}
