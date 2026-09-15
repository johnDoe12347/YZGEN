import { div } from "framer-motion/client";
import React from "react";
import { IoMdArrowDropleft } from "react-icons/io";
import { motion } from "framer-motion";
import { fadeInFR } from "../../animation";

const data = [
  {
    year: "Today",
    title: "A Trusted Private Bank for Over 32 Years",
    desc: "MOB continues to contribute to Myanmar’s financial stability with a commitment to responsible banking, customer-centric service and long-term value creation.",
  },
  {
    year: "2021 to Present",
    title: "Modernization & Strategic Growth",
    desc: "Reinforced compliance and risk management frameworks. Strengthened partnerships (including bancassurance) and introduced more digital solutions. Focused on innovation , financial inclusion and service quality cross all branches.",
  },
  {
    year: "2016 to 2020",
    title: "Digital and Service Expansion",
    desc: "Introduced modern banking channels including digital platform, card services and improved customer service standards. Expanded participation in interbank, treasury and FX markets.",
  },
  {
    year: "2005 to 2015",
    title: "Strengthening Operations",
    desc: "Enhance banking systems, governance, and internal control.Diversified services to support individuals, SMEs and corporate clients.",
  },
  {
    year: "1990s Early 2000s",
    title: "Myanmar Oriental Bank Limited is founded",
    desc: "Expended branch presence, built strong customer relationship, and established a reputation for reliable and stable banking service.",
  },
  {
    year: "1993",
    title: "Myanmar Oriental Bank Limited is founded",
    desc: "Established as a private bank under the Financial Instructions of Myanmar Law. Began operations on 18 November 1993 with founders from the banking community and business sectors.",
  },
];

const TemplateNo10 = ({ dataBlockArray = [] }) => {
  const hasRealData = dataBlockArray && dataBlockArray.length > 0;
  const displayItems = hasRealData
    ? dataBlockArray.map((block) => ({
        year: block.short_description || "Year",
        title: block.title,
        desc: block.content || "Description",
      }))
    : data;

  return (
    <div className="bg-nude">
      <div className=" cusContainer mx-auto xl:px-40 mt-20 px-6 dynamic-content">
        {displayItems.map((item, index) => (
          <div className="relative border-l-4 border-dashed border-yellow-100">
            <div key={index} className="mb-15 ml-6 relative">
              {/* <div className="absolute -left-[34px] top-10 w-4 h-4 border-2 border-dark-red rounded-full flex items-center justify-center before:content-[''] before:w-2 before:h-2 before:bg-dark-red before:rounded-full"></div> */}

              {/* Timeline Card with Angled Border */}
              <motion.div
                variants={fadeInFR(0.5)}
                initial="hidden"
                whileInView="show"
                className="  p-3 border border-gray-300">
                <div
                  className="-mt-11 bg-dark-red
             text-white -ml-1 py-1 px-8 w-fit font-bold text-lg">
                  {item.year}
                </div>
                <p className="font-bold py-3">{item.title}</p>
                <p className="text-gray px-2">{item.desc}</p>
                <div className="absolute top-8 left-[-21px] ">
                  <div className="relative">
                    <IoMdArrowDropleft className="text-4xl left-[-1px] absolute text-gray-300" />
                    <IoMdArrowDropleft className="text-4xl absolute text-white " />
                  </div>
                </div>
              </motion.div>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};

export default TemplateNo10;
