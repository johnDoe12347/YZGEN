import React from "react";
import { useLocation, useParams } from "react-router-dom";
import { templateBlocks } from "../Components/Templates/templateRegistry";
import { useDynamicPageData } from "../Hooks/useDynamicPageByPath";
import Loading from "../Loading";
import PageNotFound from "./PageNotFound";

export function DynamicPage() {
  const location = useLocation();
  const { menuItemId } = useParams();
  const isPreviewMode = location.pathname.includes("/template/preview/");
  const hookPathTarget = isPreviewMode ? menuItemId : location.pathname;
  const {
    data: layoutBlocks,
    isLoading,
    isPending,
    isFetching,
    error,
  } = useDynamicPageData(hookPathTarget, isPreviewMode, menuItemId);
  // console.log("Dynamic Engine Diagnosis:", {
  //   isPreviewMode,
  //   menuItemId,
  //   layoutBlocks,
  // });
  if (isLoading || isPending || (isFetching && !layoutBlocks)) {
    return (
      <div className="text-center py-5 text-muted">
        <Loading />
      </div>
    );
  }

  if (error || !layoutBlocks || layoutBlocks.length === 0) {
    return (
      <div className="text-center py-5 text-muted">
        {isPreviewMode ? (
          "Preview Sandbox Error: No active block data saved."
        ) : (
          <PageNotFound />
        )}
      </div>
    );
  }

  const renderLayoutBlocks = () => {
    const renderStack = [];
    let activeGridGroup = [];
    let currentGridTemplateNo = null;

    // Processing incoming data directly in the backend's pre-sorted order
    layoutBlocks.forEach((block) => {
      const isCustomArrayTemplate = [2, 6, 12, 14, 19, 29].includes(
        block.template_no,
      );

      if (isCustomArrayTemplate) {
        if (activeGridGroup.length > 0) {
          renderStack.push({
            templateNo: currentGridTemplateNo,
            isGrid: true,
            items: activeGridGroup,
          });
          activeGridGroup = [];
          currentGridTemplateNo = null;
        }

        const lastGroup = renderStack[renderStack.length - 1];
        if (lastGroup && lastGroup.templateNo === block.template_no) {
          lastGroup.items.push(block);
        } else {
          renderStack.push({
            templateNo: block.template_no,
            isGrid: false,
            isCustomArray: true,
            items: [block],
          });
        }
      } else {
        if (activeGridGroup.length > 0) {
          renderStack.push({
            templateNo: currentGridTemplateNo,
            isGrid: true,
            items: activeGridGroup,
          });
          activeGridGroup = [];
          currentGridTemplateNo = null;
        }
        renderStack.push({
          templateNo: block.template_no,
          isGrid: false,
          items: [block],
        });
      }
    });

    if (activeGridGroup.length > 0) {
      renderStack.push({
        templateNo: currentGridTemplateNo,
        isGrid: true,
        items: activeGridGroup,
      });
    }

    return renderStack.map((group, groupIdx) => {
      const TargetTemplate = templateBlocks[group.templateNo];
      if (!TargetTemplate) return null;

      if (group.isCustomArray) {
        return (
          <TargetTemplate
            key={`custom-array-${groupIdx}-${group.templateNo}`}
            blockDataArray={group.items}
          />
        );
      }

      if (!group.isGrid) {
        return (
          <TargetTemplate
            key={`row-${groupIdx}-${group.templateNo}`}
            blockData={group.items[0]}
          />
        );
      }

      return null;
    });
  };

  return (
    <main className="">
      {/* Top Banner indicating a preview state to admins */}

      {renderLayoutBlocks()}
    </main>
  );
}
