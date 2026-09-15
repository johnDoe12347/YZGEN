export const cleanDescription = (html) => {
  if (!html) return "";

  // Create a temporary DOM parser to extract clean text + decode HTML entities like &nbsp;
  const doc = new DOMParser().parseFromString(html, "text/html");
  return doc.body.textContent.trim();
};
