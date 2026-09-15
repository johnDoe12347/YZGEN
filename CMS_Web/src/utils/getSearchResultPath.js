export const getSearchResultPath = (item) => {
  // 1. Direct route_url or link_uri (if provided by CMS)
  if (item.route_url && item.route_url !== "-") {
    return item.route_url.startsWith("/")
      ? item.route_url
      : `/${item.route_url}`;
  }
  if (item.link_uri && item.link_uri !== "-") {
    return item.link_uri.startsWith("/") ? item.link_uri : `/${item.link_uri}`;
  }

  // 2. Specific Entity Routes 
  switch (item.entityType) {
    case "job_career":
      return item.id ? `/applyJob/${item.id}` : "/jobcareers";

    case "branch":
      return "/branch";

    case "post":
      return item.id ? `/post-detail/${item.id}` : "#";

    case "category":
      return item.slug ? `/explore-more/${item.slug}` : "#";

    case "document":
      return item.file_path || "#"; // Direct link to PDF/File if available

    case "page":
    case "banner":
    case "faq":
    default:
      // Fallback to slug for DynamicPage catch-all route ({ path: "*" })
      if (item.slug && item.slug !== "-") {
        const cleanSlug = item.slug.trim().replace(/^\/+/, "");
        return `/${cleanSlug}`;
      }
      return "#";
  }
};
