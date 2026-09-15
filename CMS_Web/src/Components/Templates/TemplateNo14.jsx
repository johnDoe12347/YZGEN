import React from "react";
import { useNavigate } from "react-router-dom";
import Card from "../shares/Card";
import RedButton from "../RedButton";

const TemplateNo14 = ({ blockData, blockDataArray }) => {
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  const displayItems = hasRealData
    ? blockDataArray.slice(-3).map((block) => ({
        id: block.id,
        image:
          block.featured_desktop_image_left ||
          block.featured_desktop_image_right ||
          "homeImg/dealImg.png",
        title: block.title,
        description: block.short_description,
        expiry: block.created_at || "Expires On 02/01/2027",
      }))
    : Array(4).fill({
        image: "homeImg/dealImg.png",
        title: "How To Start Using MOB",
        description:
          "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration in some form, by injected humour, or randomised words",
        expiry: "Expires On 02/01/2027",
      });
  const navigate = useNavigate();

  return (
    <section className="w-full bg-nude py-16 px-4 md:px-8 mt-10">
      <div className="cusContainer mx-auto text-center">
        <h2
          className="text-[#2D2D2D] text-3xl md:text-4xl font-extrabold tracking-tight mb-3"
          dangerouslySetInnerHTML={{
            __html: blockDataArray[0]?.category?.name || "Breaking News",
          }}
        />
        <p
          className="text-[#666666] text-sm md:text-base lg:text-lg font-medium max-w-xl mx-auto mb-12 dynamic-content"
          dangerouslySetInnerHTML={{
            __html:
              blockDataArray[0]?.category?.description ||
              "Explore our latest activities, news, and blog articles to stay informed and connected.",
          }}
        />

        {/* Card Grid */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-10 mb-12 text-left">
          {displayItems.map((item, index) => (
            <div key={index}>
              <Card
                title={item.title}
                image={item.image}
                description={item.description}
                expiry={item.expiry}
                link="/promotion"
              />
            </div>
          ))}
        </div>

        {/* View All Button */}
        <RedButton text="Explore More" onClick={() => navigate("/promotion")} />
      </div>
    </section>
  );
};

export default TemplateNo14;
