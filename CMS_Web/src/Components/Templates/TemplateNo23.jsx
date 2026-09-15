import React, { useState } from "react";
import { IoPeople } from "react-icons/io5";
import ProfileModal from "../ProfileModal";
import { motion } from "framer-motion";
import { fadeUp } from "../../animation";
import RedButton from "../RedButton";
import HeaderText from "../shares/HeaderText";
import BodyText from "../../shares/BodyText";

export default function TemplateNo23({ blockData }) {
  const [selectedMember, setSelectedMember] = useState(null);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const hasRealData = blockData && Array.isArray(blockData.bods);
  // console.log(blockData, "blockData in TemplateNo23");
  const handleOpenProfile = (member) => {
    setSelectedMember(member);
    setIsModalOpen(true);
  };

  const handleCloseProfile = () => {
    setIsModalOpen(false);
    setSelectedMember(null);
  };

  // 1. Uniformly process the data fields (handling localized object paths safely)
  const displayItems = hasRealData
    ? blockData.bods.map((block) => ({
        id: block.id,
        name: block.member_name || "Member Name",
        role: block.position || "Member Role",
        image: block.profile_url,
        description: block.member_messages || "",
      }))
    : [];

  // 2. Slice indices from the processed displayItems array
  const finalRow1 = displayItems.slice(0, 2);
  const finalRow2 = displayItems.slice(2);

  // Reusable Member Card Component mapping matched keys
  const MemberCard = ({ member }) => (
    <div className="bg-white rounded-2xl p-4 flex flex-col items-center text-center shadow-sm w-full border border-gray-100">
      <div className="w-full mb-2 overflow-hidden rounded-xl bg-gray-100">
        <img
          src={member.image || "/leaderImg.png"}
          alt={"Member Image"}
          className="w-full h-full object-cover"
        />
      </div>
      <h4 className=" font-bold text-gray-900 text-base md:text-lg tracking-tight  flex items-center justify-center px-1">
        {member.name}
      </h4>
      <p className="text-sm md:text-base font-bold text-gray-500  mb-2 flex items-center justify-center px-2">
        {member.role}
      </p>
      <RedButton
        text="View Profile"
        onClick={() => handleOpenProfile(member)}
        className="group inline-flex items-center  gap-2  text-white bg-dark-red uppercase text-[12px] px-8 py-2 font-semibold tracking-wide cursor-pointer transition-all duration-200 hover:text-dark-red"
      />
    </div>
  );
  return (
    <section className="bg-nude pt-10">
      {/* Header Section */}
      <div className="cusContainer mx-auto text-center mb-10">
        <motion.div
          variants={fadeUp(0.1)}
          initial="hidden"
          whileInView="show"
          className="inline-flex items-center gap-1.5 border border-white text-dark-red font-semibold px-3 py-1 rounded-lg mb-4">
          <span className="text-sm">
            <IoPeople />
          </span>{" "}
          Our Team
        </motion.div>
        <HeaderText text={blockData?.title} />
        <div className="text-center flex justify-center items-center mx-auto max-w-xl">
          <BodyText
            text={blockData?.short_description}
            className="text-center"
          />
        </div>
        {/* <motion.h2
          variants={fadeUp(0.2)}
          initial="hidden"
          whileInView="show"
          className="text-2xl sm:text-3xl font-extrabold text-gray-950 tracking-wide mb-3"
          dangerouslySetInnerHTML={{
            __html: blockData?.title || "BOARD OF DIRECTORS",
          }}
        /> */}
        {/* <motion.p
          variants={fadeUp(0.3)}
          initial="hidden"
          whileInView="show"
          className="text-sm md:text-base leading-relaxed mx-auto max-w-2xl dynamic-content"
          dangerouslySetInnerHTML={{
            __html:
              blockData?.short_description ||
              "Our team is passionate about creating meaningful learning experiences that help learners achieve their personal and professional goals.",
          }}
        /> */}
      </div>

      {/* Grid Rows Container */}
      <div className="bg-nude">
        <div className="cusContainer mx-auto flex flex-col  overflow-hidden p-6 gap-6">
          {/* Row 1 (2 items centered) */}
          {finalRow1.length > 0 && (
            <div className="flex flex-wrap justify-center gap-6">
              {finalRow1.map((member, index) => (
                <motion.div
                  variants={fadeUp(0.1 * index, member.id)}
                  initial="hidden"
                  whileInView="show"
                  key={member.id || index}
                  className="w-full sm:w-[calc(33.333%-1rem)] lg:w-[calc(25%-1.5rem)] min-w-[240px] max-w-[280px]">
                  <MemberCard member={member} />
                </motion.div>
              ))}
            </div>
          )}

          {/* Row 2 (3 items centered) */}
          {finalRow2.length > 0 && (
            <div className="flex flex-wrap justify-center items-center gap-6">
              {finalRow2.map((member, index) => (
                <motion.div
                  variants={fadeUp(0.2 * index, member.id)}
                  initial="hidden"
                  whileInView="show"
                  key={member.id || index}
                  className="w-full sm:w-[calc(33.333%-1rem)] lg:w-[calc(25%-1.5rem)] min-w-[240px] max-w-[280px]">
                  <MemberCard member={member} />
                </motion.div>
              ))}
            </div>
          )}

          {/* Row 3 (3 items centered) */}
          {/* {finalRow3.length > 0 && (
            <div className="flex flex-wrap justify-center gap-6">
              {finalRow3.map((member, index) => (
                <motion.div
                  variants={fadeUp(0.3 * index, member.id)}
                  initial="hidden"
                  whileInView="show"
                  key={member.id || index}
                  className="w-full sm:w-[calc(33.333%-1rem)] lg:w-[calc(25%-1.5rem)] min-w-[240px] max-w-[280px]">
                  <MemberCard member={member} />
                </motion.div>
              ))}
            </div>
          )} */}

          {/* Row 4 (2 items centered) */}
          {/* {finalRow4.length > 0 && (
            <div className="flex flex-wrap justify-center gap-6">
              {finalRow4.map((member, index) => (
                <motion.div
                  variants={fadeUp(0.4 * index, member.id)}
                  initial="hidden"
                  whileInView="show"
                  key={member.id || index}
                  className="w-full sm:w-[calc(33.333%-1rem)] lg:w-[calc(25%-1.5rem)] min-w-[240px] max-w-[280px]">
                  <MemberCard member={member} />
                </motion.div>
              ))}
            </div>
          )} */}
        </div>

        {/* Modal View Block */}
        <ProfileModal
          isOpen={isModalOpen}
          onClose={handleCloseProfile}
          member={selectedMember}
        />
      </div>
    </section>
  );
}
