// Copyright (c) 2025 Ekkodale GmbH. All rights reserved.
//
// This file is part of the gaeco platform system.
//
// Use of this file is governed by the terms of the license
// in LICENSE.md at the root of this repository.
// Unauthorized copying, modification, distribution, or use of this file,
// via any medium, is strictly prohibited except as expressly permitted
// under that license.

import {
  Box,
  Button,
  Paper,
  Step,
  StepContent,
  StepLabel,
  Stepper,
  Typography,
} from "@mui/material";
import { useState } from "react";
import { Link } from "react-router-dom";
import { GuideTopic } from "../types";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";

interface TopicWizardProps {
  topic: GuideTopic;
}

export const TopicWizard = ({ topic }: TopicWizardProps) => {
  const [activeStep, setActiveStep] = useState(0);

  const handleNext = () => {
    setActiveStep((prevActiveStep) => prevActiveStep + 1);
  };

  const handleBack = () => {
    setActiveStep((prevActiveStep) => prevActiveStep - 1);
  };

  const handleReset = () => {
    setActiveStep(0);
  };

  return (
    <div className="p-6 max-w-5xl mx-auto">
      <Box sx={{ mb: 3 }}>
        <Button component={Link} to="/" startIcon={<ArrowBackIcon />}>
          Back to Guide Overview
        </Button>
      </Box>

      <Typography variant="h3" gutterBottom>
        {topic.title}
      </Typography>
      <Typography variant="subtitle1" color="text.secondary">
        {topic.description}
      </Typography>

      <Paper sx={{ p: 4, mt: 4 }}>
        <Stepper activeStep={activeStep} orientation="vertical">
          {topic.steps.map((step, index) => (
            <Step key={step.label}>
              <StepLabel>
                <Typography variant="h6">{step.label}</Typography>
              </StepLabel>
              <StepContent>
                <Box sx={{ mb: 2, mt: 1 }}>
                  {step.content}
                  <Box sx={{ mb: 2, mt: 3 }}>
                    <div>
                      <Button
                        variant="contained"
                        onClick={handleNext}
                        sx={{ mt: 1, mr: 1 }}
                      >
                        {index === topic.steps.length - 1
                          ? "Finish"
                          : "Continue"}
                      </Button>
                      <Button
                        disabled={index === 0}
                        onClick={handleBack}
                        sx={{ mt: 1, mr: 1 }}
                      >
                        Back
                      </Button>
                    </div>
                  </Box>
                </Box>
              </StepContent>
            </Step>
          ))}
        </Stepper>
        {activeStep === topic.steps.length && (
          <Paper square elevation={0} sx={{ p: 3, bgcolor: "action.hover" }}>
            <Typography>
              All steps completed - you&apos;ve finished this guide!
            </Typography>
            <Button onClick={handleReset} sx={{ mt: 1, mr: 1 }}>
              Restart Guide
            </Button>
            <Button component={Link} to="/" sx={{ mt: 1, mr: 1 }}>
              Back to Overview
            </Button>
          </Paper>
        )}
      </Paper>
    </div>
  );
};
