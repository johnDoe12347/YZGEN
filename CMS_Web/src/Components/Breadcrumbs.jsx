import React from "react";
import { Link, useLocation } from "react-router-dom";

const DynamicDataBreadcrumb = ({ menuResponse }) => {
  const location = useLocation();
  const currentPath = location.pathname;

  // 1. Extract the raw array from your "data" key
  const menuData = menuResponse?.data || [];

  // Helper function to build our breadcrumb trail
  const getBreadcrumbTrail = () => {
    // If we're on the landing home route
    if (currentPath === "/" || currentPath === "/home") {
      return [{ title: "Home", url: "/home" }];
    }

    const trail = [{ title: "Home", url: "/home" }];

    // 2. Scan through data to find a match
    for (const menu of menuData) {
      // Check if current URL matches the top-level Menu route
      if (menu.menu_route !== "-" && currentPath === menu.menu_route) {
        trail.push({ title: menu.name, url: menu.menu_route });
        return trail;
      }

      // Check if current URL matches any sub-level menu_items
      if (menu.menu_items && menu.menu_items.length > 0) {
        const matchingSubItem = menu.menu_items.find(
          (item) => item.route_url !== "-" && item.route_url === currentPath,
        );

        if (matchingSubItem) {
          // Push parent menu first, then the specific page item
          const parentRoute = menu.menu_route !== "-" ? menu.menu_route : "#";
          trail.push({ title: menu.name, url: parentRoute });
          trail.push({
            title: matchingSubItem.title,
            url: matchingSubItem.route_url,
          });
          return trail;
        }
      }
    }

    // Fallback if URL isn't explicitly defined in your JSON
    // Splits fallback paths: /careers/jobcareer -> ["careers", "jobcareer"]
    const fallbacks = currentPath.split("/").filter(Boolean);
    fallbacks.forEach((path, idx) => {
      const url = "/" + fallbacks.slice(0, idx + 1).join("/");
      trail.push({
        title: path.replace(/-/g, " ").toUpperCase(),
        url: url,
      });
    });

    return trail;
  };

  const breadcrumbs = getBreadcrumbTrail();

  return (
    <nav aria-label="breadcrumb" style={{ marginBottom: "20px" }}>
      <ol style={{ display: "flex", listStyle: "none", padding: 0, margin: 0 }}>
        {breadcrumbs.map((crumb, index) => {
          const isLast = index === breadcrumbs.length - 1;

          return (
            <li
              key={index}
              style={{
                display: "flex",
                alignItems: "center",
                fontSize: "14px",
              }}>
              {index > 0 && (
                <span style={{ margin: "0 8px", color: "#ccc" }}>/</span>
              )}

              {isLast || crumb.url === "#" ? (
                <span
                  aria-current={isLast ? "page" : undefined}
                  style={{
                    color: isLast ? "#333" : "#666",
                    fontWeight: isLast ? "600" : "normal",
                  }}>
                  {crumb.title}
                </span>
              ) : (
                <Link
                  to={crumb.url}
                  style={{ color: "#0066cc", textDecoration: "none" }}>
                  {crumb.title}
                </Link>
              )}
            </li>
          );
        })}
      </ol>
    </nav>
  );
};

export default DynamicDataBreadcrumb;
