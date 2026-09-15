import React from "react";
const missionVision = [
  {
    icon: "aboutImg/mission.svg",
    title: "OUR VISION",
    text: "To become a modern financial powerhouse propelling the prosperous growth in Myanmar.",
  },
  {
    icon: "aboutImg/vision.svg",
    title: "OUR MISSION",
    text: "Mobilize all resources t o support customers' pursuit of their financial dreams.",
    text1:
      "Offer rewarding career opportunities for employees to realize their full potential.",
    text2:
      "Bank on integrity, prudence and compliance to provide sustainable return  to investors.",
  },
];

const MissionVision = () => {
  return (
    <>
      <div className="flex flex-col justify-center items-centerpb-10">
        {missionVision.map((item, i) => {
          return (
            <div className="flex flex-col justify-center items-center space-y-3 my-3 ">
              <img src={item.icon} alt={item.title} />
              <p className="font-bold text-2xl text-dard-blue">{item.title}</p>
              <ul className=" text-dard-blue list-disc list-inside text-left ">
                {item.text && <li>{item.text}</li>}
                {item.text1 && <li>{item.text1}</li>}
                {item.text2 && <li>{item.text2}</li>}
              </ul>
            </div>
          );
        })}
      </div>
    </>
  );
};

export default MissionVision;
