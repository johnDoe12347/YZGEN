const Img = Array(6).fill({ image: "/PartnersImg/image 1.png" });

export const PartnersImg = Img.map((_, index) => ({
  image: `/HomeImg/partnerLogo${index + 1}.png`,
  delay: `0.${index}`,
}));

export const BusinessCardData = [
  {
    Businessimg: "businessImg/businessImg1.png",
    Businesstitle: "Eugenia Cafe",
    location: "Yangon, Ahlone",
    text: "A cozy neighborhood café in Ahlone, known for its premium coffee and fresh pastries. With Zapp Cashier, customers enjoy fast and cashless payments for a smooth café experience.",
    delay: 0.3,
  },
  {
    Businessimg: "businessImg/businessImg2.png",
    Businesstitle: "Petro King",
    location: "Nation Wide",
    text: "Operating a few stations in select regions, Petro King also imports and distributes fuel locally. By using our POS system with Zapp Cashier, they provide quick, reliable, and secure payments at the pump.",
    delay: 0.4,
  },
  {
    Businessimg: "businessImg/businessImg3.png",
    Businesstitle: "AKN Drinking Water",
    location: "Yangon, Hlegu",
    text: "AKN provides safe and clean bottled water to households and businesses in Hlegu and nearby areas. With Zapp Cashier, their customers can order and pay conveniently through secure cashless transactions.",
    delay: 0.5,
  },
];

export const ProgramCardData = [
  {
    ProgramImg: "ProgramImg/Image (3).png",
    Programtilte: "IT Training",
    text: "Read More",
    delay: 0.2,
  },
  {
    ProgramImg: "ProgramImg/Image (4).png",
    Programtilte: "Japanese Language Training",
    text: "Read More",
    delay: 0.3,
  },
  {
    ProgramImg: "ProgramImg/Image (6).png",
    Programtilte: "RISO Program",
    text: "Read More",
    delay: 0.4,
  },
];

export const pages = [
  { name: "Home", path: "/" },
  { name: "AboutUs", path: "/about-us" },
  {
    name: "OurProducts",
    path: "/products",
    subPages: [
      { name: "Web Development", path: "/service/web-development" },
      { name: "App Development", path: "/service/app-development" },
    ],
  },
  { name: "Our Activities", path: "/activities" },
  { name: "ContactUs", path: "/contact-us" },
];

export const RemarkText = [
  {
    img: "correctIcon.svg",
    title: "Expanded Customer Reach & Enhanced Sales",
    // text: "ReasonListText2",
    delay: 0.2,
  },
  {
    img: "correctIcon.svg",
    title: "Track Performance & Commissions",
    // text: "ReasonListText4",
    delay: 0.3,
  },
  {
    img: "correctIcon.svg",
    title: "Seamless & Secure Transaction Experience",
    // text: "ReasonListText6",
    delay: 0.4,
  },
  {
    img: "correctIcon.svg",
    title: "Mutual Growth Through Data-Driven Insights",
    // text: "ReasonListText8",
    delay: 0.4,
  },
  {
    img: "correctIcon.svg",
    title: "Mutual Growth Through Data-Driven Insights",
    // text: "ReasonListText8",
    delay: 0.4,
  },
  {
    img: "correctIcon.svg",
    title: "Cost-Effective & Operational Efficiency",
    // text: "ReasonListText8",
    delay: 0.4,
  },
  {
    img: "correctIcon.svg",
    title: "Build Long-Term Business Partnerships",
    // text: "ReasonListText8",
    delay: 0.4,
  },
];
export const PaymentAcceptance = [
  {
    img: "correctIcon.svg",
    title: "Works with all major e-wallets",
    // text: "ReasonListText2",
    delay: 0.2,
  },
  {
    img: "correctIcon.svg",
    title: "Instant payment confirmation",
    // text: "ReasonListText4",
    delay: 0.3,
  },
  {
    img: "correctIcon.svg",
    title: "Secure, reliable transactions",
    // text: "ReasonListText6",
    delay: 0.4,
  },
  {
    img: "correctIcon.svg",
    title: "Perfect for shops, cafes & services",
    // text: "ReasonListText8",
    delay: 0.4,
  },
];
export const MMIPOSCategories = [
  {
    img: "correctIcon.svg",
    title: "Inventory & stock management",
    // text: "ReasonListText2",
    delay: 0.2,
  },
  {
    img: "correctIcon.svg",
    title: "Fast & accurate billing",
    // text: "ReasonListText4",
    delay: 0.3,
  },
  {
    img: "correctIcon.svg",
    title: "Sales analytics & reports",
    // text: "ReasonListText6",
    delay: 0.4,
  },
  {
    img: "correctIcon.svg",
    title: "Customer loyalty & CRM tools",
    // text: "ReasonListText8",
    delay: 0.4,
  },
];
export const ZappPartnerChoice = [
  {
    img: "correctIcon.svg",
    title: "Expand your reach with nationwide merchants",
    // text: "ReasonListText2",
    delay: 0.2,
  },
  {
    img: "correctIcon.svg",
    title: "Trusted, secure platform built for agents",
    // text: "ReasonListText4",
    delay: 0.3,
  },
  {
    img: "correctIcon.svg",
    title: "Exclusive rewards & incentives",
    // text: "ReasonListText6",
    delay: 0.4,
  },
  {
    img: "correctIcon.svg",
    title: "Support from the MM Invest team",
    // text: "ReasonListText8",
    delay: 0.4,
  },
];

export const DirectorsContent = [
  {
    img: "/AboutUsPageImg/Photo (1).png",
    name: "Mr. Hisayuki Kimata",
    text: "President",
  },
  {
    img: "/AboutUsPageImg/Photo (2).png",
    name: "Mr. Htun Tauk Zaw",
    text: "Vice President",
  },
  {
    img: "/AboutUsPageImg/Photo.png",
    name: "Mr. Zaw Moe Thant",
    text: "Executive Director",
  },
  {
    img: "/AboutUsPageImg/Photo (1).png",
    name: "Mr. Myo Lin Soe",
    text: "Executive Director",
  },
];

export const techImg = [
  "/TechSkill/css.png",
  "/TechSkill/js.png",
  "/TechSkill/ruby.png",
  "/TechSkill/mixpanel.png",
  "/TechSkill/framer.png",
];
export const techSkills = [
  { img: "/TechSkill/html.png", tech: "HTML5" },
  { img: "/TechSkill/css.png", tech: "CSS 3" },
  { img: "/TechSkill/js.png", tech: "JavaScript" },
  { img: "/TechSkill/ruby.png", tech: "Ruby" },
  { img: "/TechSkill/mixpanel.png", tech: "Mixpanel" },
  { img: "/TechSkill/framer.png", tech: "Framer" },
];

export const GroupDevelopment = [
  {
    img: "correctIcon.svg",
    title: "HRListText1",
    text: "HRListText2",
    delay: 0.2,
  },
  {
    img: "correctIcon.svg",
    title: "HRListText3",
    text: "HRListText4",
    delay: 0.3,
  },
  {
    img: "correctIcon.svg",
    title: "HRListText5",
    text: "HRListText6",
    delay: 0.4,
  },
  {
    img: "correctIcon.svg",
    title: "HRListText7",
    text: "HRListText8",
    delay: 0.4,
  },
];

export const Experience = [
  {
    img: "correctIcon.svg",
    title: "AchievementText4",
    text: "AchievementText5",
    delay: 0.2,
  },
];
