import React from "react";
import Card from "../../shares/Card";

const TemplateNo31 = ({ text, title, items = [] }) => {
  // console.log(items, "item");
  return (
    <div className="bg-nude py-10 w-full overflow-hidden">
      {/* Header Section */}
      <div className="flex flex-col justify-center items-center mb-8 md:mb-10 text-center px-4">
        {title && (
          <p
            className="text-xl sm:text-2xl font-bold"
            dangerouslySetInnerHTML={{ __html: title }}
          />
        )}
        {text && (
          <p
            className="text-sm sm:text-base max-w-2xl mt-2"
            dangerouslySetInnerHTML={{ __html: text }}
          />
        )}
      </div>

      {/* Grid Section */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 cusContainer mx-auto px-4  gap-y-10 gap-x-8 lg:gap-x-18 xl:gap-x-30 pb-10">
        {items.map((item, i) => (
          <Card
            key={item.id || i}
            img={item.img}
            title={item.title}
            mainTitle={item.mainTitle}
            text={item.text}
            readMore={item.readMore}
            icon={item.icon}
            delay={0.1 * (i + 1)}
            url={item.slug}
          />
        ))}
      </div>
    </div>
  );
};

export default TemplateNo31;
