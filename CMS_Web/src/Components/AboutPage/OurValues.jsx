import React from "react";

const ourValuesData = [
  {
    title: "Integrity",
    text: "We uphold honesty, transparency, and ethical conduct in every decision and every relationship. We operate with accountability to maintain trust with our customers, partners, and regulators.",
    icon: "aboutImg/defaultImg.png",
  },
  {
    title: "Customer Commitment",
    text: "We prioritize the needs of our clients by providing reliable service, tailored financial solutions, and proactive support that helps them grow with confidence.",
    icon: "aboutImg/defaultImg.png",
  },
  {
    title: "Innovation",
    text: "We embrace modern technology and forward-thinking ideas to simplify financial services and create a more accessible and efficient banking experience for all customers.",
    icon: "aboutImg/defaultImg.png",
  },
  {
    title: "Operational Excellence",
    text: "We strive for consistent performance and strong governance while ensuring stability and sound risk management across all banking activities.",
    icon: "aboutImg/defaultImg.png",
  },
  {
    title: "Partnership and Collaboration",
    text: "We work closely with corporate clients, SMEs, and financial institutions to build mutually beneficial relationships that drive sustainable business growth.",
    icon: "aboutImg/defaultImg.png",
  },
  {
    title: "People Development",
    text: "We invest in the growth and potential of our employees, creating an environment where talent thrives and leadership strengthens the future of the bank.",
    icon: "aboutImg/defaultImg.png",
  },
  {
    title: "Community Responsibility",
    text: "We contribute to social and economic development by supporting education, financial inclusion, and community well-being for a more resilient Myanmar.",
    icon: "aboutImg/defaultImg.png",
    isLast: true,
  },
];

const OurValues = () => {
  return (
    <section className="bg-white py-16 px-6 md:px-12 lg:px-24">
      <div className="max-w-6xl mx-auto">
        {/* Section Heading with Border lines mimicking the layout */}
        <div className="flex items-center justify-center gap-4 mb-12">
          <div className="hidden md:block flex-1 border-t-2 border-dashed border-blue"></div>
          <h2 className="text-3xl font-bold text-dard-blue text-center whitespace-nowrap">
            Our Value
          </h2>
          <div className="hidden md:block flex-1 border-t-2 border-dashed border-blue"></div>
        </div>

        {/* The Grid System */}
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6 justify-center">
          {ourValuesData.map((value, i) => (
            <div
              key={i}
              className={`flex flex-col sm:flex-row items-center sm:items-start gap-4 p-6 bg-white border border-blue-200 rounded-2xl shadow-sm hover:shadow-md transition-shadow duration-300 ${
                value.isLast
                  ? "md:col-span-2 md:max-w-xl md:mx-auto w-full"
                  : ""
              }`}>
              {/* Inner Graphic/Avatar Container */}
              <div className="flex-shrink-0 w-20 h-20 bg-gray-50 rounded-xl flex items-center justify-center p-2 border border-gray-100">
                <img
                  src={value.icon}
                  alt={`${value.title} icon`}
                  className="w-full h-full object-contain"
                />
              </div>

              {/* Text Blocks */}
              <div className="text-center sm:text-left">
                <h3 className="text-xl font-bold text-blue-500 mb-2">
                  {value.title}
                </h3>
                <p className="text-gray-600 text-sm leading-relaxed font-normal">
                  {value.text}
                </p>
              </div>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
};

export default OurValues;
