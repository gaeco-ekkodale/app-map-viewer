// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { useParams } from "react-router-dom";
import { TopicWizard } from "../components/TopicWizard";
import { projectStructureTopic } from "../content/projectStructure";
import { routingTopic } from "../content/routing";
import { assetsTopic } from "../content/assets";
import { envVarsTopic } from "../content/envVars";

import { authenticationTopic } from "../content/authentication";
import { apiClientTopic } from "../content/apiClient";
import { microfrontendTopic } from "../content/microfrontend";
import { stylingTopic } from "../content/styling";
import { dependenciesTopic } from "../content/dependencies";

export const GuideTopicPage = () => {
  const { topicId } = useParams();

  const topics = {
    structure: projectStructureTopic,
    microfrontend: microfrontendTopic,
    dependencies: dependenciesTopic,
    routing: routingTopic,
    auth: authenticationTopic,
    "api-client": apiClientTopic,
    styling: stylingTopic,
    assets: assetsTopic,
    "env-vars": envVarsTopic,
  };

  const topic = topics[topicId as keyof typeof topics];

  if (!topic) {
    return <div>Topic not found</div>;
  }

  return <TopicWizard topic={topic} />;
};
