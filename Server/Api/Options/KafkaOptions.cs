// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

using System.ComponentModel.DataAnnotations;
using Confluent.Kafka;

namespace Gaeco.MapViewer.Api.Options;

/// <summary>
/// The broker and the login of the service's client. Consumer groups, topics and the reading
/// settings are fixed in code and in the projection packages.
/// </summary>
public class KafkaOptions
{
    /// <summary>The name of the configuration section for Kafka settings.</summary>
    public const string SectionName = "Kafka";

    /// <summary>The broker's bootstrap address, from <c>KAFKA_ADDRESS</c>.</summary>
    [Required]
    public required string Address { get; set; }

    /// <summary>The Keycloak token endpoint: <c>&lt;keycloak&gt;/realms/&lt;realm&gt;/protocol/openid-connect/token</c>.</summary>
    [Required]
    public required string TokenEndpoint { get; set; }

    /// <summary>The service's client, from <see cref="AppClient.IdKey"/>.</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>The secret of <see cref="ClientId"/>, from <see cref="AppClient.SecretKey"/>.</summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>Reads the section and takes the client from the configuration; fails without it.</summary>
    public static KafkaOptions From(IConfiguration configuration)
    {
        var options = configuration.GetSection(SectionName).Get<KafkaOptions>()
                      ?? throw new InvalidOperationException("The Kafka configuration is missing.");
        options.ClientId = AppClient.Id(configuration);
        options.ClientSecret = AppClient.Secret(configuration);
        return options;
    }

    /// <summary>A consumer group of the service: the client id, a dot and the purpose.</summary>
    public string ConsumerGroup(string purpose) => $"{ClientId}.{purpose}";

    /// <summary>
    /// The login to the broker: SASL/OAUTHBEARER with an access token of the client's service
    /// account and the scope <c>kafka</c>.
    /// </summary>
    public void ApplyLogin(ClientConfig config)
    {
        config.SecurityProtocol = SecurityProtocol.SaslPlaintext;
        config.SaslMechanism = SaslMechanism.OAuthBearer;
        config.SaslOauthbearerMethod = SaslOauthbearerMethod.Oidc;
        config.SaslOauthbearerTokenEndpointUrl = TokenEndpoint;
        config.SaslOauthbearerClientId = ClientId;
        config.SaslOauthbearerClientSecret = ClientSecret;
        config.SaslOauthbearerScope = "kafka";
    }
}
