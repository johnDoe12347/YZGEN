import React from "react";
import { useNavigate } from "react-router-dom"; // 1. Import useNavigate
import { LuArrowRight } from "react-icons/lu";
import Hero from "../News/Hero";
import RedButton from "../../RedButton";
import MobBankAnnouncements from "../Announcement/MobBankAnnouncements";

// Mock Data representing the promotions
const MOCK_PROMOTIONS = [
  {
    id: 1,
    title: "Western Union ငွေလွှဲထုတ်ယူသူများအတွက် Cash Bonus Promotion",
    subtitle:
      "ပြည်ပသို့ ထွက်ခွာသူများအား အသေးသုံးနိုင်ငံခြားငွေ ငွေသားရောင်းချပေးခြင်း",
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration in some form, by injected humour, or randomized words which don't look even. There are many variations of passages of Lorem Ipsum available, but the majority",
    image: "promotion/promotionImg.png",
    date: "June 19, 2026",
    category: "Promotions",
  },
  {
    id: 2,
    title: "Western Union Cash Bonus Promotion",
    subtitle: "Promotion 2 Detail Title",
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration...",
    image: "promotion/promotionImg.png",
    date: "June 18, 2026",
    category: "News",
  },
  {
    id: 3,
    title: "Western Union Cash Bonus Promotion",
    subtitle: "Promotion 3 Detail Title",
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration...",
    image: "promotion/promotionImg.png",
    date: "June 17, 2026",
    category: "Promotions",
  },
];
const ANNOUNCEMENTS_MOCK = [
  {
    id: 1,
    title: "How To Protect Your App With A Model Based On JSONDiff",
    badge: "MARKET",
    date: "27 AUGUST, 2026",
    readTime: "23 MINS",
    image: "announcement/announcement.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
  {
    id: 2,
    title: "Beyond Algorithms: Skills Of Designers That AI Can't Replicate",
    badge: "CRYPTO",
    date: "27 AUGUST, 2026",
    readTime: "20 MINS",
    image: "announcement/announcement1.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
  {
    id: 3,
    title: "A Comprehensive Checklist For Design Workshops",
    badge: "ECONOMY",
    date: "27 AUGUST, 2026",
    readTime: "23 MINS",
    image: "announcement/announcement2.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
  {
    id: 4,
    title: "Overcoming The Challenges Of Creation For Informational Websites",
    badge: "NEWS",
    date: "27 AUGUST, 2026",
    readTime: "20 MINS",
    image: "announcement/announcement3.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
  {
    id: 5,
    title: "A Comprehensive Checklist For Design Workshops",
    badge: "ECONOMY",
    date: "27 AUGUST, 2026",
    readTime: "23 MINS",
    image: "announcement/announcement.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
  {
    id: 6,
    title: "Overcoming The Challenges Of Creation For Informational Websites",
    badge: "NEWS",
    date: "27 AUGUST, 2026",
    readTime: "20 MINS",
    image: "announcement/announcement2.png",
    excerpt:
      "Browned Butter And Brown Sugar Caramelly Goodness Crispy Edges Thick And Soft Centers And Melty Little Puddles Of Chocolate. Y First Favorite.",
  },
];

const POPULAR_NEWS_MOCK = [
  {
    id: 1,
    badge: "NEWS",
    title: "Inspiring Web Design And UX Showcases",
    date: "27 AUGUST, 2026",
    readTime: "20 MINS",
  },
  {
    id: 2,
    badge: "CRYPTO",
    title: "Getting Internationalization (I18n) Right With Remix And",
    date: "27 AUGUST, 2026",
    readTime: "23 MINS",
  },
  {
    id: 3,
    badge: "ECONOMY",
    title: "A Step-By-Step Guide To Building Accessible Carousels",
    date: "27 AUGUST, 2026",
    readTime: "23 MINS",
  },
  {
    id: 4,
    badge: "ECONOMY",
    title: "A Step-By-Step Guide To Building Accessible Carousels",
    date: "27 AUGUST, 2026",
    readTime: "23 MINS",
  },
];

export default function Promotion() {
  const navigate = useNavigate();

  const handleSelectPromo = (id) => {
    navigate(`/promotion-detail/${id}`);
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  return (
    <>
      <Hero />
      <section className="bg-white px-4">
        <div className="cusContainer mx-auto text-center">
          {/* Header Elements */}
          <h2 className="text-3xl font-extrabold text-gray-900 mb-3 tracking-tight">
            MOB Bank Promotion
          </h2>
          <p className="text-sm text-gray-600 mb-12 max-w-2xl mx-auto font-medium">
            Explore our latest activities, news, and blog articles to stay
            informed and connected.
          </p>

          {/* Dynamic Card Grid Layout */}
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6 mb-12">
            {MOCK_PROMOTIONS.map((item) => (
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
      <MobBankAnnouncements
        title="MOB Bank Promotions"
        data={ANNOUNCEMENTS_MOCK}
        popularData={POPULAR_NEWS_MOCK}
        leftTitle1="Get MOB Bank Announcement"
        leftTitle2="Get All The Top Stories From Blogs To Keep Track."
      />
    </>
  );
}
