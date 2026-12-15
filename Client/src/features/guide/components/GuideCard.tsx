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
  Card,
  CardActionArea,
  CardContent,
  Typography,
} from "@mui/material";
import { Link } from "react-router-dom";
import { ReactNode } from "react";

interface GuideCardProps {
  title: string;
  description: string;
  to: string;
  icon?: ReactNode;
}

export const GuideCard = ({ title, description, to, icon }: GuideCardProps) => {
  return (
    <Card sx={{ height: "100%" }}>
      <CardActionArea component={Link} to={to} sx={{ height: "100%", p: 2 }}>
        <CardContent>
          <div className="flex items-center gap-4 mb-4">
            {icon}
            <Typography variant="h5" component="div">
              {title}
            </Typography>
          </div>
          <Typography variant="body2" color="text.secondary">
            {description}
          </Typography>
        </CardContent>
      </CardActionArea>
    </Card>
  );
};
