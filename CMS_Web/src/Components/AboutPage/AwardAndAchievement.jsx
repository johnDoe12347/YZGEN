import React from "react";
import MarkIcon from "../shares/MarkIcon";
import List from "../shares/List";
import RedButton from "../RedButton";
const listData = [
  "Internal Quality Era Award (Gold)",
  "International Quality Era Award (Gold)",
  "Best Corporate Governance Bank Myanmar 2019 Winner Best SME Bank (2016)",
];

const AwardAndAchievement = () => {
  return (
    <>
      <div className="cusContainer mx-auto flex justify-start gap-30 items-center py-20  px-10">
        <div className="">
          <img
            src="awardsImg/awardImg.png"
            alt="award image"
            className="w-full rounded-tr-[100px] rounded-tl-xl rounded-br-xl rounded-bl-[100px]"
          />
        </div>
        <div>
          <p className="text-3xl text-red-100 font-bold leading-10">
            AWARD AND <br /> ACHIEVEMENT
          </p>
          <p className="py-10 text-gray-600">Loren loren loren loren</p>
          <List listData={listData} />
          <RedButton text="View MOB Achievement" className="mt-5" />
        </div>
      </div>
    </>
  );
};

export default AwardAndAchievement;
