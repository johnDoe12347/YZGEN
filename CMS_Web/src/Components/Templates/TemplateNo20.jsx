import React from "react";
import { motion } from "framer-motion";
import { fadeIn, fadeInFL, fadeUp } from "../../animation";
import { scaleUp } from "../../animation";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";
// Mock data structure prepared for future API binding
const statsData = [
  {
    id: 1,
    number: "20",
    title: "Currency Exchange",
    description: "Includes pixel-perfect icons, flags, logos and more.",
  },
  {
    id: 2,
    number: "29+",
    title: "Relationship Local Bank",
    description: "Includes pixel-perfect icons, flags, logos and more.",
  },
  {
    id: 3,
    number: "48+",
    title: "Local Branches",
    description: "Includes pixel-perfect icons, flags, logos and more.",
  },
  {
    id: 4,
    number: "550+",
    title: "Media assets",
    description: "Includes pixel-perfect icons, flags, logos and more.",
  },
];

export default function TemplateNo20({ blockData, blockDataArray }) {
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  const hasRealData = blockDataArray && blockDataArray.length > 0;
  const displayItems = activeBlock
    ? activeBlock?.posts.map((block) => ({
        id: block.id,
        icon: block?.featured_desktop_image || "N/A",
        title: block.title || "N/A",
        description: block.short_description || "N/A",
      }))
    : statsData;

  console.log(activeBlock, "templae 20 ");
  return (
    <div className=" text-[#1A1A1A] bg-nude antialiased selection:bg-red-200">
      <div className="cusContainer mx-auto px-6 py-16 md:py-24 space-y-12">
        {/* Header Section */}
        <section className="space-y-4">
          <HeaderText text={activeBlock?.title} />
          <BodyText text={activeBlock?.content} />
          {/* <motion.h2
            variants={fadeInFL(0.1)}
            initial="hidden"
            whileInView="show"
            className="text-xl md:text-2xl font-black uppercase tracking-wider text-black"
            dangerouslySetInnerHTML={{
              __html: blockDataArray[0]?.title || "About Us",
            }}></motion.h2> */}
          {/* <motion.p
            variants={fadeUp(0.3)}
            initial="hidden"
            whileInView="show"
            className="text-sm md:text-lg leading-relaxed  font-normal"
            dangerouslySetInnerHTML={{
              __html:
                blockDataArray[0]?.content ||
                "Upon approval from the Central Bank of Myanmar, the bank was among  the first few selected financial institutions that were allowed to deal in foreign currencies and international banking. It was among the first batch of six private banks to be permitted to open  currency exchange counters in the country. The bank has now opened  20 currency exchange counters in the commercial cities of Yangon and  other business hub areas. As a leading member of the Myanmar Payment Union, the bank has introduced ATM and POS debit card and credit  card facilities for the promotion of electronic payment systems in the country. The bank has developed an overseas network by  establishing corresponding banking relationships with 29 banks in local and 57 banks in worldwide. The bank has also signed a partnership agreement with Western Union through which customers  could transfer funds using its affiliated network from/to over a hundred countries from/to the bank.",
            }}></motion.p> */}
        </section>

        <hr className="border-t border-gray-200" />

        {/* Dynamic Stats Grid Component */}
        <section className="grid grid-cols-2 md:grid-cols-4 gap-8 md:gap-6 py-4">
          {displayItems.map((stat) => (
            <div key={stat.id} className="space-y-2 group">
              <img src={stat.icon} alt="icon image" className="w-20 h-20" />
              {/* <motion.div
                variants={fadeIn(0.4)}
                initial="hidden"
                whileInView="show"
                className="text-3xl md:text-4xl font-black text-red-100 tracking-tight transition-transform duration-200 group-hover:scale-105 origin-left"
                dangerouslySetInnerHTML={{ __html: stat.icon }}></motion.div> */}
              <motion.h3
                variants={fadeInFL(0.5)}
                initial="hidden"
                whileInView="show"
                className="text-sm md:text-lg font-bold text-black leading-snug"
                dangerouslySetInnerHTML={{ __html: stat.title }}></motion.h3>
              <motion.p
                variants={fadeInFL(0.6)}
                initial="hidden"
                whileInView="show"
                className="text-sm md:text-lg text-gray-500 leading-normal font-normal dynamic-content"
                dangerouslySetInnerHTML={{
                  __html: stat.description,
                }}></motion.p>
            </div>
          ))}
        </section>

        <hr className="border-t border-gray-200" />

        {/* Footer/Subsidiary Section */}
        <section className="pt-2">
          <BodyText text={activeBlock?.short_description} />
          {/* <motion.p
            variants={fadeUp(0.7)}
            initial="hidden"
            whileInView="show"
            className="text-sm md:text-lg leading-relaxed font-normal dynamic-content"
            dangerouslySetInnerHTML={{
              __html:
                blockDataArray[0]?.short_description ||
                "Apart from its core banking business, MOB established the Oriental<br>Leasing Company Limited (OLCL), as a subsidiary, extending financial<br>assistance to its customers in acquiring their household and other<br>durable consumer items. The bank owns 99% of the company's share<br>capital.",
            }}></motion.p> */}
        </section>
      </div>
    </div>
  );
}
