import React from "react";
import Hero from "../Components/HomePage/News/Hero";
import RedButton from "../Components/RedButton";
import MobBankAnnouncements from "../Components/HomePage/Announcement/MobBankAnnouncements";
const announcements = [
  {
    id: 1,
    category: "",
    title: "Western Union Cash Bonus Promotion",
    image: "csrImg/csr.png",
  },
  {
    id: 2,
    category: "",
    title: "The Potentially Dangerous Non-Accessibility Of Cookie",
    image: "csrImg/csr1.png",
  },
  {
    id: 3,
    category: "",
    title: "The Growing Need For Effective Password Management",
    image: "csrImg/csr2.png",
  },
  {
    id: 3,
    category: "",
    title: "The Growing Need For Effective Password Management",
    image: "csrImg/csr2.png",
  },
  {
    id: 3,
    category: "",
    title: "The Growing Need For Effective Password Management",
    image: "csrImg/csr1.png",
  },
  {
    id: 3,
    category: "",
    title: "The Growing Need For Effective Password Management",
    image: "csrImg/csr2.png",
  },
  {
    id: 3,
    category: "",
    title: "The Growing Need For Effective Password Management",
    image: "csrImg/csr1.png",
  },
  {
    id: 3,
    category: "",
    title: "The Growing Need For Effective Password Management",
    image: "csrImg/csr.png",
  },
  {
    id: 3,
    category: "",
    title: "The Growing Need For Effective Password Management",
    image: "csrImg/csr2.png",
  },
  {
    id: 3,
    category: "",
    title: "The Growing Need For Effective Password Management",
    image: "csrImg/csr1.png",
  },
  {
    id: 3,
    category: "",
    title: "The Growing Need For Effective Password Management",
    image: "csrImg/csr2.png",
  },
];
// const ANNOUNCEMENTS_MOCK = [
//   {
//     id: 1,
//     title: "How To Protect Your App With A Model Based On JSONDiff",
//     badge: "MARKET",
//     date: "27 AUGUST, 2026",
//     readTime: "23 MINS",
//     image: "announcement/announcement.png",
//     excerpt:
//       "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
//   },
//   {
//     id: 2,
//     title: "Beyond Algorithms: Skills Of Designers That AI Can't Replicate",
//     badge: "CRYPTO",
//     date: "27 AUGUST, 2026",
//     readTime: "20 MINS",
//     image: "announcement/announcement1.png",
//     excerpt:
//       "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
//   },
//   {
//     id: 3,
//     title: "A Comprehensive Checklist For Design Workshops",
//     badge: "ECONOMY",
//     date: "27 AUGUST, 2026",
//     readTime: "23 MINS",
//     image: "announcement/announcement2.png",
//     excerpt:
//       "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
//   },
//   {
//     id: 4,
//     title: "Overcoming The Challenges Of Creation For Informational Websites",
//     badge: "NEWS",
//     date: "27 AUGUST, 2026",
//     readTime: "20 MINS",
//     image: "announcement/announcement3.png",
//     excerpt:
//       "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
//   },
//   {
//     id: 5,
//     title: "A Comprehensive Checklist For Design Workshops",
//     badge: "ECONOMY",
//     date: "27 AUGUST, 2026",
//     readTime: "23 MINS",
//     image: "announcement/announcement.png",
//     excerpt:
//       "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
//   },
//   {
//     id: 6,
//     title: "Overcoming The Challenges Of Creation For Informational Websites",
//     badge: "NEWS",
//     date: "27 AUGUST, 2026",
//     readTime: "20 MINS",
//     image: "announcement/announcement2.png",
//     excerpt:
//       "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
//   },
// ];
// const POPULAR_NEWS_MOCK = [
//   {
//     id: 1,
//     badge: "NEWS",
//     title: "Inspiring Web Design And UX Showcases",
//     date: "27 AUGUST, 2026",
//     readTime: "20 MINS",
//   },
//   {
//     id: 2,
//     badge: "CRYPTO",
//     title: "Getting Internationalization (I18n) Right With Remix And",
//     date: "27 AUGUST, 2026",
//     readTime: "23 MINS",
//   },
//   {
//     id: 3,
//     badge: "ECONOMY",
//     title: "A Step-By-Step Guide To Building Accessible Carousels",
//     date: "27 AUGUST, 2026",
//     readTime: "23 MINS",
//   },
//   {
//     id: 4,
//     badge: "ECONOMY",
//     title: "A Step-By-Step Guide To Building Accessible Carousels",
//     date: "27 AUGUST, 2026",
//     readTime: "23 MINS",
//   },
// ];
const CSR = () => {
  return (
    <>
      <Hero />
      <section className="bg-white px-4">
        <div className="cusContainer mx-auto text-center">
          {/* Header Elements */}
          <h2 className="text-3xl font-extrabold text-gray-900 mb-3 tracking-tight">
            Sustainability (CSR)
          </h2>
          <p className="text-sm text-gray-600 mb-12 max-w-2xl mx-auto font-medium">
            Explore our latest activities, news, and blog articles to stay
            informed and connected.
          </p>

          {/* Dynamic Card Grid Layout */}
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6 mb-12">
            {announcements.map((item) => (
              <div
                key={item.id}
                className="relative group 2xl:h-[500px] xl:h-[420px] h-[350px]  w-full overflow-hidden rounded-sm shadow-md cursor-pointer">
                {/* Card Image Cover background */}
                <img
                  src={item.image}
                  alt={item.title}
                  className="absolute inset-0 w-full h-full object-cover transition-transform duration-500 group-hover:scale-105"
                />

                {/* Dark Linear Gradient Overlay for text readability */}
                <div className="absolute inset-0 bg-gradient-to-t from-black/90 via-black/40 to-transparent" />

                {/* Text Context Content Block */}
                <div className="absolute bottom-0 left-1/2 -translate-x-1/2 p-5 text-left flex flex-col backdrop-blur-[3px] w-full justify-center items-center">
                  {/* Embedded individual RedButton */}
                  <div className="pb-4">
                    <RedButton
                      text="Read More"
                      className="py-2 px-4 text-[10px] normal-case bg-red-100 "
                      onClick={() => handleSelectAnnouncement(item.id)}
                    />
                  </div>
                  <span className="text-[11px] font-medium text-gray-300 uppercase tracking-wider mb-2">
                    {item.category}
                  </span>
                  <h3 className="text-white font-bold text-[15px] leading-snug mb-4 line-clamp-2">
                    {item.title}
                  </h3>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>
      {/* <MobBankAnnouncements
        title="MOB Bank CSR Activity"
        data={ANNOUNCEMENTS_MOCK}
        popularData={POPULAR_NEWS_MOCK}
        leftTitle1="Get MOB Bank Announcement"
        leftTitle2="Get All The Top Stories From Blogs To Keep Track."
      /> */}
    </>
  );
};

export default CSR;
