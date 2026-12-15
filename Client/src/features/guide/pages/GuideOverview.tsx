// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import { Typography, Box, Button } from "@mui/material";
import { GuideCard } from "../components/GuideCard";
import { projectStructureTopic } from "../content/projectStructure";
import { routingTopic } from "../content/routing";
import { assetsTopic } from "../content/assets";
import { envVarsTopic } from "../content/envVars";
import { Link } from "react-router-dom";
import { createRoute } from "../../../utils/routing";

import { authenticationTopic } from "../content/authentication";
import { apiClientTopic } from "../content/apiClient";
import { microfrontendTopic } from "../content/microfrontend";
import { stylingTopic } from "../content/styling";
import { dependenciesTopic } from "../content/dependencies";

export const GuideOverview = () => {
  const topics = [
    projectStructureTopic,
    microfrontendTopic,
    dependenciesTopic,
    routingTopic,
    authenticationTopic,
    apiClientTopic,
    stylingTopic,
    assetsTopic,
    envVarsTopic,
  ];

  return (
    <div className="p-6 max-w-7xl mx-auto">
      <Box sx={{ mb: 6 }}>
        <Box
          sx={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "flex-start",
          }}
        >
          <div>
            <Typography variant="h3" gutterBottom>
              Plugin Boilerplate Guide
            </Typography>
            <Typography variant="subtitle1" color="text.secondary">
              Welcome to the interactive documentation for the Plugin
              Boilerplate. This guide is designed to help you understand the
              core concepts, architecture, and best practices for building
              scalable microfrontends.
            </Typography>
            <Typography variant="body1" color="text.secondary">
              Select a topic below to start a step-by-step wizard that will walk
              you through everything from project structure and routing to
              authentication and API integration.
            </Typography>
          </div>
          <Button
            variant="contained"
            color="primary"
            component={Link}
            to={createRoute("/")}
            sx={{ minWidth: "150px" }}
          >
            Go to Plugin
          </Button>
        </Box>
      </Box>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        {topics.map((topic) => (
          <div key={topic.id}>
            <GuideCard
              title={topic.title}
              description={topic.description}
              to={`/guide/${topic.id}`}
              icon={topic.icon}
            />
          </div>
        ))}
      </div>
    </div>
  );
};
