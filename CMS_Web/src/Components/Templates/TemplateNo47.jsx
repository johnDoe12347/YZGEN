import React from "react";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

const TemplateNo47 = ({ blockData, blockDataArray }) => {
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;

  // 2. Resolve dynamic background image
  const bgImage =
    activeBlock?.featured_desktop_image_left ||
    activeBlock?.featured_desktop_image_right ||
    activeBlock?.featured_desktop_image;

  return (
    <section
      className="relative w-full py-20 md:py-28 lg:py-36 px-4 sm:px-6 lg:px-8 bg-cover bg-center bg-no-repeat overflow-hidden flex items-center justify-center text-center"
      style={{
        backgroundImage: bgImage ? `url('${bgImage}')` : undefined,
      }}>
      {/* Hero Content Container */}
      <div className="relative z-10 max-w-4xl mx-auto flex flex-col items-center justify-center space-y-4 text-white">
        {/* Title */}
        {activeBlock?.category?.name && (
          <HeaderText
            text={activeBlock?.category?.name}
            className="text-white text-3xl sm:text-4xl md:text-5xl lg:text-6xl font-bold tracking-tight"
          />
        )}

        {/* Content / Main Headline */}
        {activeBlock?.content && (
          <BodyText
            text={activeBlock?.content}
            className="text-white/95 text-base sm:text-lg md:text-xl font-medium max-w-2xl leading-relaxed"
          />
        )}

        {/* Short Description / Subtitle */}
        {activeBlock?.short_description && (
          <BodyText
            text={activeBlock?.short_description}
            className="text-white/80 text-sm sm:text-base md:text-lg font-normal max-w-xl leading-relaxed"
          />
        )}
      </div>
    </section>
  );
};

export default TemplateNo47;
