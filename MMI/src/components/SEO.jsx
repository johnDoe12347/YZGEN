// src/components/SEO.jsx
import React from "react";
import { Helmet } from "react-helmet-async";

export const SEO = ({ title, description, focusKeyword }) => {
  return (
    <Helmet>
      {/* Page Title */}
      <title>{title ? `${title} | MM Invest` : "MM Invest"}</title>

      {/* Meta Description */}
      {description && <meta name="description" content={description} />}

      {/* Focus Keywords */}
      {focusKeyword && <meta name="keywords" content={focusKeyword} />}
    </Helmet>
  );
};
