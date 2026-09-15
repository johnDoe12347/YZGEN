import React from "react";
import Card from "../../shares/Card";
import RedButton from "../../RedButton";
import { useNavigate } from "react-router-dom";

const Promotion = () => {
  const navigate = useNavigate();
  const deals = Array(4).fill({
    image: "homeImg/dealImg.png",
    title: "How To Start Using MOB",
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration in some form, by injected humour, or randomised words",
    expiry: "Expires On 02/01/2027",
  });

  return (
    <section className="w-full bg-nude py-16 px-4 md:px-8 mt-10">
      <div className="cusContainer mx-auto text-center">
        <h2 className="text-[#2D2D2D] text-3xl md:text-4xl font-extrabold tracking-tight mb-3">
          Promotions
        </h2>
        <p className="text-[#666666] text-xs md:text-sm font-medium max-w-xl mx-auto mb-12">
          Explore our latest activities, news, and blog articles to stay
          informed and connected.
        </p>

        {/* Card Grid */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6 mb-12 text-left">
          {deals.map((deal, index) => (
            <div key={index}>
              <Card
                title={deal.title}
                image={deal.image}
                description={deal.description}
                expiry={deal.expiry}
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

export default Promotion;
