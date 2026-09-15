import React from "react";
import {
  FaFacebookF,
  FaLinkedinIn,
  FaPinterest,
  FaTwitter,
  FaYoutube,
} from "react-icons/fa6";
import { IoLogoInstagram } from "react-icons/io";
import { IoArrowForwardSharp } from "react-icons/io5";

// MOCK DATA (Ready to be replaced by API)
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

const SOCIALS_MOCK = [
  { name: "Facebook", icon: <FaFacebookF /> },
  { name: "Twitter", icon: <FaTwitter /> },
  { name: "Instagram", icon: <IoLogoInstagram /> },
  { name: "Youtube", icon: <FaYoutube /> },
  { name: "LinkedIn", icon: <FaLinkedinIn /> },
  { name: "Pinterest", icon: <FaPinterest /> },
];

export default function MobBankAnnouncements({
  title,
  data,
  popularData,
  leftTitle1,
  leftTitle2,
}) {
  const handleSubscribe = (e) => {
    e.preventDefault();
    // Handle newsletter subscription logic here
    alert("Subscribed successfully!");
  };

  return (
    <div className="cusContainer mx-auto px-4 py-10  s text-slate-800 bg-white">
      {/* TWO-COLUMN LAYOUT */}
      <div className="grid grid-cols-1 lg:grid-cols-12 lg:gap-20 gap-10">
        {/* MAIN CONTENT: ANNOUNCEMENTS GRID (8 Columns) */}
        <div className="lg:col-span-8">
          {/* SECTION HEADER */}
          <div className="flex justify-between items-end border-b border-gray-100 pb-3 mb-8">
            <div>
              <h2 className="text-xl font-bold text-dark-blue tracking-tight">
                {title}
              </h2>
              <div className="w-8 h-0.5 bg-red-600 mt-1"></div>
            </div>
            <button className=" font-semibold text-dark-blue  border border-gray-400/20 px-2 py-1 rounded  transition-colors flex items-center gap-1">
              VIEW ALL{" "}
              <span className="text-red-100 -rotate-45">
                <IoArrowForwardSharp />
              </span>
            </button>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-x-6 gap-y-8">
            {data.map((item) => (
              <article key={item.id} className="group flex flex-col space-y-3">
                {/* Image Container with Badge */}
                <div className="relative aspect-[16/10] w-full overflow-hidden rounded-md bg-gray-100">
                  <img
                    src={item.image}
                    alt={item.title}
                    className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
                  />
                  <span
                    className={`absolute top-3 left-3 text-[10px] font-bold text-white tracking-wider px-2 py-0.5 rounded shadow-sm bg-red-100`}>
                    {item.badge}
                  </span>
                </div>
                {/* Article Title */}
                <h3 className="text-base font-bold text-dark-blue leading-snug group-hover:text-red-600 transition-colors line-clamp-2 cursor-pointer">
                  {item.title}
                </h3>

                {/* Article Meta */}
                <div className="flex items-center space-x-4 text-[11px] font-medium text-gray-400">
                  <span className="flex items-center gap-1">
                    {/* Calendar Icon */}
                    <svg
                      className="w-3.5 h-3.5"
                      fill="none"
                      stroke="currentColor"
                      strokeWidth="2"
                      viewBox="0 0 24 24">
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"
                      />
                    </svg>
                    {item.date}
                  </span>
                  <span className="flex items-center gap-1">
                    {/* Clock Icon */}
                    <svg
                      className="w-3.5 h-3.5"
                      fill="none"
                      stroke="currentColor"
                      strokeWidth="2"
                      viewBox="0 0 24 24">
                      <path
                        strokeLinecap="round"
                        strokeLinejoin="round"
                        d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"
                      />
                    </svg>
                    {item.readTime}
                  </span>
                </div>

                {/* Article Excerpt */}
                <p className="text-xs text-gray-500 leading-relaxed line-clamp-3">
                  {item.excerpt}
                </p>
              </article>
            ))}
          </div>
        </div>

        {/* SIDEBAR CONTENT (4 Columns) */}
        <aside className="lg:col-span-4 space-y-8">
          {/* 1. Follow Us On Section */}
          <div>
            <div className="border-b border-gray-100 pb-2 mb-4">
              <h3 className="text-xl font-bold text-dark-blue">Follow Us On</h3>
              <div className="w-6 h-0.5 bg-red-100 mt-1"></div>
            </div>
            <div className="grid grid-cols-2 gap-2">
              {SOCIALS_MOCK.map((social) => (
                <a
                  key={social.name}
                  href={`#${social.name.toLowerCase()}`}
                  className="flex items-center space-x-2 px-3 py-2 bg-slate-50 border border-slate-100 hover:bg-slate-100 rounded text-slate-600 hover:text-[#0f294a] transition-all">
                  <span className="pl-8">{social.icon}</span>
                  <span className="text-xs font-medium">{social.name}</span>
                </a>
              ))}
            </div>
          </div>

          {/* 2. Newsletter Subscription Box */}
          <div className="bg-dark-blue/95 text-white p-8 rounded-lg text-center shadow-lg">
            <p className="text-xl font-bold tracking-tight mb-2">
              {leftTitle1}
            </p>
            <p className="text-[11px] text-slate-300 mb-5 max-w-[150px] mx-auto">
              {leftTitle2}
            </p>

            <form
              onSubmit={handleSubscribe}
              className="space-y-3 text-center px-20    ">
              <input
                type="email"
                required
                placeholder="Enter your e-mail"
                className="w-full px-3 py-2.5 placeholder:text-center text-xs rounded text-slate-900 bg-white placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-red-500"
              />

              <button
                type="submit"
                className="w-full py-2.5 bg-red-100 hover:bg-red-700 transition-colors text-white text-xs uppercase tracking-wider rounded">
                Subscribe Now
              </button>

              <label className="flex items-start items-center space-x-2 pt-2 cursor-pointer">
                <input
                  type="checkbox"
                  required
                  className="mt-0.5 w-3.5 h-3.5 accent-red-600 rounded"
                />
                <span className="text-[10px] text-slate-400 select-none">
                  I agree to the terms & conditions.
                </span>
              </label>
            </form>
          </div>

          {/* 3. Popular News Section */}
          <div>
            <div className="border-b border-gray-100 pb-2 mb-4">
              <h3 className="text-sm font-bold text-dark-blue">Popular News</h3>
              <div className="w-6 h-0.5 bg-red-600 mt-1"></div>
            </div>
            <div className="aspect-[15/8] w-full overflow-hidden rounded-md py-5">
              <img
                src="announcement/announcement.png"
                alt="Announcement"
                className="w-full h-full object-cover"
              />
            </div>

            <div className="divide-y divide-gray-100">
              {popularData.map((news) => (
                <div
                  key={news.id}
                  className="py-3.5 first:pt-0 last:pb-0 group">
                  <span className="inline-block text-[9px] border border-gray-400 rounded-md p-1 font-bold tracking-wider text-gray-400 mb-1">
                    {news.badge}
                  </span>
                  <h4 className=" font-bold text-dark-blue leading-snug group-hover:text-red-600 transition-colors cursor-pointer line-clamp-2">
                    {news.title}
                  </h4>
                  <div className="flex items-center space-x-3 text-[10px] text-gray-400 mt-1.5">
                    <span className="flex items-center gap-1">{news.date}</span>
                    <span className="flex items-center gap-1">
                      {news.readTime}
                    </span>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </aside>
      </div>
    </div>
  );
}
