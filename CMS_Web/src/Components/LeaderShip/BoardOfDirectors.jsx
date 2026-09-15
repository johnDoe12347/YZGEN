import React from "react";
import { IoPeople } from "react-icons/io5";

export default function BoardOfDirectors() {
  const row1 = [
    {
      name: "DAW KYI KYI THAN",
      role: "CHAIRMAN",
      image: "leadersImg/leader.png",
    },
    {
      name: "KAUNG HTET (NEO) ZAW",
      role: "CEO",
      image: "leadersImg/leader1.png",
    },
  ];

  const row2 = [
    {
      name: "DAW PHYO THU HTWE",
      role: "DEPUTY MANAGING DIRECTOR",
      image: "leadersImg/leader2.png",
    },
    {
      name: "U HLA KYI",
      role: "DIRECTOR",
      image: "leadersImg/leader3.png",
    },
    {
      name: "DAW KYAING KYAING SEIN",
      role: "DIRECTOR",
      image: "leadersImg/leader4.png",
    },
    {
      name: "U NYO MYINT",
      role: "DIRECTOR",
      image: "leadersImg/leader5.png",
    },
  ];

  const row3 = [
    {
      name: "U MYA BU",
      role: "DIRECTOR",
      image: "leadersImg/leader6.png",
    },
    {
      name: "U AUNG THAN",
      role: "DIRECTOR",
      image: "leadersImg/leader7.png",
    },
    {
      name: "U MYINT SWE",
      role: "DIRECTOR",
      image: "leadersImg/leader8.png",
    },
    {
      name: "Dr. MOE MOE KHAING",
      role: "DIRECTOR",
      image: "leadersImg/leader9.png",
    },
  ];

  // Reusable Member Card Component
  const MemberCard = ({ member }) => (
    <div className="bg-white rounded-2xl p-4 flex flex-col items-center text-center shadow-sm w-full  border border-gray-100">
      <div className="w-full aspect-[4/3] mb-4 overflow-hidden rounded-xl bg-gray-100">
        <img
          src={member.image}
          alt={member.name}
          className="w-full h-full object-cover"
        />
      </div>
      <h4 className="text-xs font-bold text-gray-900 tracking-tight min-h-[32px] flex items-center justify-center px-1">
        {member.name}
      </h4>
      <p className="text-[10px] font-bold text-gray-500 tracking-wide uppercase mb-4 min-h-[24px] flex items-center justify-center px-2">
        {member.role}
      </p>
      <button className="bg-[#7A0C1E] hover:bg-[#5A0814] text-white text-[11px] font-medium py-2 px-6 rounded-md transition-colors duration-200 w-full max-w-[140px]">
        View Profile
      </button>
    </div>
  );

  return (
    <section className="bg-white py-16 px-4 sm:px-6 lg:px-8  s">
      {/* Header Section */}
      <div className="cusContainer mx-auto text-center mb-10">
        <div className="inline-flex items-center gap-1.5  border border-nude text-dark-red font-semibold px-3 py-1 rounded-lg mb-4">
          <span className="text-sm">
            <IoPeople />
          </span>{" "}
          Our Team
        </div>
        <h2 className="text-2xl sm:text-3xl font-extrabold text-gray-950 tracking-wide mb-3">
          BOARD OF DIRECTORS
        </h2>
        <p className=" text-sm leading-relaxed mx-auto">
          Our team is passionate about creating meaningful learning experiences
          that help learners achieve their personal and professional goals.
        </p>
      </div>

      {/* Grid Container Rows */}
      <div className="cusContainer mx-auto bg-nude flex flex-col rounded-2xl overflow-hidden ">
        {/* Row 1 Container */}
        <div className="p-6 rounded-t-4xl flex flex-wrap justify-center gap-6">
          {row1.map((member, index) => (
            <div
              key={index}
              className="w-full sm:w-[calc(25%-1.5rem)] min-w-[250px]">
              <MemberCard member={member} />
            </div>
          ))}
        </div>

        {/* Row 2 Container */}
        <div className=" p-6 border-t-6 border-white rounded-t-2xl grid lg:grid-cols-4 sm:grid-cols-2 grid-cols-1 gap-6">
          {row2.map((member, index) => (
            <MemberCard key={index} member={member} />
          ))}
        </div>

        {/* Row 3 Container */}
        <div className=" p-6 border-t-6 border-white rounded-t-2xl grid lg:grid-cols-4 sm:grid-cols-2 grid-cols-1 gap-6">
          {row3.map((member, index) => (
            <MemberCard key={index} member={member} />
          ))}
        </div>
      </div>
    </section>
  );
}
