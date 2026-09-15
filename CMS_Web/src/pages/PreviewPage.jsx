// src/pages/PreviewPage.jsx
import React, { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { templateBlocks } from "../Components/Templates/templateRegistry";

export function PreviewPage() {
  const { menuItemId } = useParams();
  const [layoutBlocks, setLayoutBlocks] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const fetchPreviewData = async () => {
      setIsLoading(true);
      setError(null);
      try {
        // Construct target API URL matching your backend setup
        const apiUrl = `https://tst-cms-api.samuraigiant.com/api/page/menu_item_id/${menuItemId}/published_preview?lng=en`;

        const response = await fetch(apiUrl);
        if (!response.ok) {
          throw new Error(
            `Failed to fetch preview data (Status: ${response.status})`,
          );
        }

        const json = await response.json();
        // Adjust depending on whether your API wraps blocks inside a data property (e.g., json.data)
        const blocks = Array.isArray(json) ? json : json.data || [];
        setLayoutBlocks(blocks);
      } catch (err) {
        setError(
          err.message || "An error occurred fetching the preview framework.",
        );
      } finally {
        setIsLoading(false);
      }
    };

    fetchPreviewData();
  }, [menuItemId]);

  if (isLoading) {
    return (
      <div className="text-center py-5 text-muted">
        Building dynamic preview environment...
      </div>
    );
  }

  if (error || !layoutBlocks || layoutBlocks.length === 0) {
    return (
      <div className="text-center py-5 text-danger">
        {error
          ? `Preview Error: ${error}`
          : "404 - No component layouts assigned to this preview context."}
      </div>
    );
  }

  // Reuse your exact filtering, sorting, and block rendering assembly pattern
  const renderLayoutBlocks = () => {
    const renderStack = [];

    const sortedBlocks = [...layoutBlocks]
      .filter(
        (block) => block && typeof block === "object" && "template_no" in block,
      )
      .sort((a, b) => {
        const orderA =
          a.sort_order !== undefined && a.sort_order !== null
            ? a.sort_order
            : 999;
        const orderB =
          b.sort_order !== undefined && b.sort_order !== null
            ? b.sort_order
            : 999;
        return orderA - orderB;
      });

    sortedBlocks.forEach((block) => {
      const isCustomArrayTemplate = [
        2, 6, 9, 12, 13, 14, 15, 19, 20, 28, 29,
      ].includes(block.template_no);

      if (isCustomArrayTemplate) {
        const lastGroup = renderStack[renderStack.length - 1];
        if (lastGroup && lastGroup.templateNo === block.template_no) {
          lastGroup.items.push(block);
        } else {
          renderStack.push({
            templateNo: block.template_no,
            isCustomArray: true,
            items: [block],
          });
        }
      } else {
        renderStack.push({
          templateNo: block.template_no,
          isCustomArray: false,
          items: [block],
        });
      }
    });

    return renderStack.map((group, groupIdx) => {
      const TargetTemplate = templateBlocks[group.templateNo];
      if (!TargetTemplate) return null;

      if (group.isCustomArray) {
        return (
          <TargetTemplate
            key={`preview-array-${groupIdx}-${group.templateNo}`}
            blockDataArray={group.items}
          />
        );
      }

      return (
        <TargetTemplate
          key={`preview-row-${groupIdx}-${group.templateNo}`}
          blockData={group.items[0]}
        />
      );
    });
  };

  return (
    <main className="omni-page-builder-canvas w-full overflow-x-hidden content-preview-mode">
      <div className="bg-warning text-dark text-center py-1 small font-weight-bold tracking-wide">
        PREVIEW MODE — Menu Item: {menuItemId}
      </div>
      {renderLayoutBlocks()}
    </main>
  );
}
