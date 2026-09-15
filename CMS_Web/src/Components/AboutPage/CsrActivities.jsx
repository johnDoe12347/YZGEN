import React from "react";

export default function CsrActivities() {
  const activities = [
    {
      id: 1,
      image: "aboutImg/activityImg.png",
      date: "Sep 9, 2024",
      title:
        "COVID-19 ကာကွယ်ဆေးဝယ်ယူရရှိရေး ရန်ပုံငွေ အတွက် မြန်မာအရှေ့တိုင်းဘဏ်မှတစ်ဆင့် ငွေလွှဲဝန်ဆောင်ခ (အခမဲ့) ဖြင့် လှူဒါန်းနိုင်ပါပြီ",
      isBurmese: true,
    },
    {
      id: 2,
      image: "aboutImg/activityImg1.png",
      date: "Sep 9, 2024",
      title: "Myanmar Traditional Htamanè Sticky Rice Festival",
      isBurmese: false,
    },
    {
      id: 3,
      image: "aboutImg/activityImg2.png",
      date: "Sep 9, 2024",
      title: "Bago Children's Book Literature Festival",
      isBurmese: false,
    },
    {
      id: 4,
      image: "aboutImg/activityImg3.png",
      date: "Sep 9, 2024",
      title: "The 26th Commemoration of the Myanmar Oriental Bank Limited",
      isBurmese: false,
    },
  ];

  return (
    <section className="w-full max-w-7xl mx-auto px-4 py-8 bg-white ">
      {/* Header Section */}
      <div className="flex items-center justify-between border-b border-gray-300 pb-3 mb-8">
        <h2 className="text-2xl font-bold tracking-wide text-gray-800">
          CSR ACTIVITIES
        </h2>
        <a
          href="#view-all"
          className="flex items-center gap-1 text-sm font-medium text-gray-600 hover:text-gray-900 transition-colors duration-200">
          View All
          <svg
            xmlns="http://www.w3.org/2000/svg"
            fill="none"
            viewBox="0 0 24 24"
            strokeWidth={1.5}
            stroke="currentColor"
            className="w-5 h-5 border border-gray-400 rounded-full p-0.5">
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              d="M13.5 4.5L21 12m0 0l-7.5 7.5M21 12H3"
            />
          </svg>
        </a>
      </div>

      {/* Grid Grid Layout */}
      <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6">
        {activities.map((activity) => (
          <article key={activity.id} className="group cursor-pointer">
            {/* Image Container with Rounded Corners */}
            <div className="overflow-hidden rounded-xl bg-gray-100 aspect-[4/3] mb-4 shadow-sm border border-gray-100">
              <img
                src={activity.image}
                alt={activity.title}
                className="w-full h-full object-cover group-hover:scale-105 transition-transform duration-300 ease-in-out"
                loading="lazy"
              />
            </div>

            {/* Meta Info */}
            <div className="flex items-center gap-2 text-xs text-gray-500 mb-2 font-medium">
              <span>Activities</span>
              <span className="text-gray-300">—</span>
              <time dateTime="2024-09-09">{activity.date}</time>
            </div>

            {/* Title Block */}
            <h3
              className={`text-gray-800 font-semibold line-clamp-3 group-hover:text-blue-600 transition-colors duration-200 ${
                activity.isBurmese
                  ? "text-base leading-relaxed font-padauk" // Optimized for Burmese readability
                  : "text-sm leading-snug"
              }`}>
              {activity.title}
            </h3>
          </article>
        ))}
      </div>
    </section>
  );
}
