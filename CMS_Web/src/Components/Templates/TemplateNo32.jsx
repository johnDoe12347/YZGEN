import React from "react";
import Card from "../../shares/Card";
import { useNavigate } from "react-router-dom";

const TemplateNo32 = ({ blockData, blockDataArray }) => {
  const navigate = useNavigate();

  // 1. Resolve active block object payload cleanly
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);

  // Safeguard if component mounted prematurely without context records
  if (!activeBlock) return null;

  // 2. Extract nested database posts array collections securely
  const postsData = activeBlock?.posts || [];

  // Fallback structural mock array list matching your old card signature
  const fallbackItems = [
    {
      title: "Sample Title 1",
      text: "Description 1",
      img: "homeImg/oritentalImg.png",
    },
    {
      title: "Sample Title 2",
      text: "Description 2",
      img: "homeImg/oritentalImg.png",
    },
    {
      title: "Sample Title 3",
      text: "Description 3",
      img: "homeImg/oritentalImg.png",
    },
  ];

  // 3. Normalise array records matching Card property interfaces
  const displayItems =
    postsData.length > 0
      ? postsData.map((post, i) => ({
          id: post.id,
          img:
            post.featured_desktop_image ||
            post.featured_mobile_image ||
            "homeImg/oritentalImg.png",
          title: activeBlock?.category?.name || "Service",
          mainTitle: post.title,
          text: post.short_description || post.content,
          readMore: "Read More",
          slug: `/post-detail/${post.id}`,
          delay: 0.1 * (i + 1),
          rawData: post,
        }))
      : fallbackItems.map((item, i) => ({
          ...item,
          mainTitle: item.title,
          readMore: "Read More",
          delay: 0.1 * (i + 1),
          slug: "/",
        }));

  return (
    <>
      {/* Kept your exact design wrapper style configuration */}
      <div className="bg-nude py-10">
        {/* Dynamic Header Block — Bound cleanly with dangerouslySetInnerHTML safely */}
        <div className="flex flex-col justify-center mb-10 items-center">
          <p
            className="text-2xl font-bold"
            dangerouslySetInnerHTML={{
              __html: activeBlock?.category?.name || "Our Services",
            }}
          />
          <p
            dangerouslySetInnerHTML={{
              __html: activeBlock?.category?.short_description || "",
            }}
          />
        </div>

        {/* Kept your exact original responsive Grid layouts, gaps, and custom widths parameters */}
        <div className="grid lg:grid-cols-3 md:grid-cols-2 grid-cols-1 px-30 cusContainer mx-auto gap-x-40 gap-y-20 pb-10 md:pt-0 pt-20">
          {displayItems.map((item, i) => (
            <div
              key={item.id || i}
              className="cursor-pointer"
              onClick={() => {
                if (item.rawData) {
                  navigate(item.slug, { state: item.rawData });
                }
              }}>
              <Card
                img={item.img}
                title={item.title}
                mainTitle={item.mainTitle}
                text={item.text}
                readMore={item.readMore}
                icon={item.icon}
                delay={item.delay}
              />
            </div>
          ))}
        </div>
      </div>
    </>
  );
};

export default TemplateNo32;
