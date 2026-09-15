// import React from "react";
// import HeroSection from "../Components/HomePage/HeroSection";
// import ExchangeRate from "../Components/HomePage/ExchangeRate";
// import Service from "../Components/HomePage/Service";
// import Union from "../Components/Union";
// import PnbDigi from "../Components/HomePage/PnbDigi";
// import { img } from "framer-motion/client";
// import MiniServices from "../Components/HomePage/MiniServices";
// import PartnerShip from "../Components/HomePage/PartnerShip";
// import YellowBar from "../Components/YellowBar";
// import Oritental from "../Components/HomePage/Oritental";
// import AppFeatureSection from "../Components/HomePage/AppFeatureSection";
// import DealsAndOffers from "../Components/HomePage/News/BreakingNews";
// import QuestionsBanner from "../Components/HomePage/QuestionsBanner";
// import BankServicesRow from "../Components/BankServicesRow";
// import ClientRelationshipSection from "../Components/HomePage/ClientRelationshipSection";
// import ActivitiesAndBlogs from "../Components/HomePage/ActivitiesAndBlogs";
// import { data, useLocation } from "react-router-dom";
// import { useMenuItems } from "../Hooks/useMenuItems";
// import { useHomeData } from "../Hooks/useHomeData";
// import { useTemplateApi2 } from "../Hooks/useTemplateApi2";
// import HomeSlider from "../Components/HomePage/HomeSlider";
// const socialIcon = [
//   "/homeImg/apple.svg",
//   "/homeImg/facebook.svg",
//   "/homeImg/x.svg",
//   "/homeImg/linkIn.svg",
//   "/homeImg/youtube.svg",
//   "/homeImg/whatsapp.svg",
// ];
// const miniservices = [
//   { img: "/homeImg/houseIcon.svg", title: "Account Service" },
//   { img: "/homeImg/houseIcon.svg", title: "Business Lending" },
//   { img: "/homeImg/houseIcon.svg", title: "Trade Finance & Remittance" },
//   { img: "/homeImg/houseIcon.svg", title: "Business Cash Management" },
//   { img: "/homeImg/houseIcon.svg", title: "Treasury Service" },
// ];
// const Home = () => {
//   const { data: homePage, isLoading, error } = useHomeData(1);
//   // const { data: template2Data, isLoading, error } = useTemplateApi2(2);
//   if (isLoading) return <div>Loading layout...</div>;
//   if (!homePage) return <div>No home page content published yet.</div>;
//   return (
//     <>
//       {/* Floating Social Icons */}
//       {/* <HeroSection data={homePage} /> */}
//       <HomeSlider />
//       <BankServicesRow />
//       {/* Oritental */}
//       <Oritental />
//       <AppFeatureSection />
    //   <ClientRelationshipSection />
//       {/* <ExchangeRate /> */}
//       <ActivitiesAndBlogs />
//       {/* <Service /> */}
//       {/* <DealsAndOffers /> */}
//       <QuestionsBanner />
//       {/* <Union />
//       <ChairManMessage />
//       <PnbDigi />
//       <PartnerShip />
//       <YellowBar /> */}
//     </>
//   );
// };

// export default Home;
