import React from "react";
// Added 'Link' to the router imports below:
import { useParams, useNavigate, Link } from "react-router-dom";

// Centralizing data access so it's readable by the component
const MOCK_PROMOTIONS = [
  {
    id: 1,
    title: "Western Union ငွေလွှဲထုတ်ယူသူများအတွက် Cash Bonus Promotion",
    subtitle:
      "ပြည်ပသို့ ထွက်ခွာသူများအား အသေးသုံးနိုင်ငံခြားငွေ ငွေသားရောင်းချပေးခြင်း",
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration in some form, by injected humour, or randomized words which don't look even. There are many variations of passages of Lorem Ipsum available, but the majority",
    image: "/promotion/promotionImg.png",
    date: "June 19, 2026",
    category: "Promotions",
  },
  {
    id: 2,
    title: "Western Union Cash Bonus Promotion",
    subtitle: "Promotion 2 Detail Title",
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration...",
    image: "/promotion/promotionImg.png",
    date: "June 18, 2026",
    category: "News",
  },
  {
    id: 3,
    title: "Western Union Cash Bonus Promotion",
    subtitle: "Promotion 3 Detail Title",
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration...",
    image: "/promotion/promotionImg.png",
    date: "June 17, 2026",
    category: "Promotions",
  },
  {
    id: 4,
    title: "Western Union Cash Bonus Promotion",
    subtitle: "Promotion 4 Detail Title",
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration...",
    image: "/promotion/promotionImg.png",
    date: "June 16, 2026",
    category: "News",
  },
  {
    id: 5,
    title: "Western Union Cash Bonus Promotion",
    subtitle: "Promotion 5 Detail Title",
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration...",
    image: "/promotion/promotionImg.png",
    date: "June 15, 2026",
    category: "Promotions",
  },
  {
    id: 6,
    title: "Western Union Cash Bonus Promotion",
    subtitle: "Promotion 6 Detail Title",
    description:
      "There are many variations of passages of Lorem Ipsum available, but the majority have suffered alteration...",
    image: "/promotion/promotionImg.png",
    date: "June 14, 2026",
    category: "News",
  },
];

const PromotionDetail = () => {
  const { id } = useParams();
  const navigate = useNavigate();

  // Find matching promo based on dynamic ID segment parsing string/numbers safely
  const selectedPromo = MOCK_PROMOTIONS.find((p) => p.id === Number(id));

  // Handler for similar items footer selection
  const handleSelectPromo = (promoId) => {
    navigate(`/promotion-detail/${promoId}`);
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  // Safe fallback guard if item doesn't exist
  if (!selectedPromo) {
    return (
      <div className="text-center py-24">
        <h3 className="text-xl font-bold text-slate-800">
          Promotion Not Found
        </h3>
        <button
          onClick={() => navigate("/promotion")}
          className="mt-4 text-sm text-[#72091c] font-bold underline">
          Return to Promotions List
        </button>
      </div>
    );
  }

  return (
    <div className="cusContainer mx-auto  p-6 md:p-10 rounded-sm my-10">
      <button
        onClick={() => navigate("/promotion")}
        className="mb-6 text-xs font-bold text-slate-500 hover:text-slate-800 transition flex items-center gap-1">
        ← Back to Promotions List
      </button>

      <img
        src={selectedPromo.image}
        alt="Detail Banner"
        className="w-full h-[600px] object-cover"
      />

      {/* Badges and Meta Details */}
      <div className="flex justify-between items-center text-[10px] mt-2 uppercase tracking-widest font-mono">
        <div className="flex gap-2">
          <span className="border  px-2 py-0.5 rounded  ">
            {selectedPromo.category}
          </span>
          <span className="border  px-2 py-0.5 rounded  ">Development</span>
        </div>
        <div>{selectedPromo.date}</div>
      </div>

      {/* Article Body Text Placeholder in Myanmar Language context */}
      <div className="text-sm  leading-relaxed space-y-4 pb-12">
        <p className="text-2xl pt-2 pb-10">
          ပြည်ပသို့ ထွက်ခွာသူများအား အသေးသုံးနိုင်ငံခြားငွေ
          ငွေသားရောင်းချပေးခြင်း။
        </p>
        <p>
          မြန်မာနိုင်ငံတော်ဗဟိုဘဏ်၏ ညွှန်ကြားချက်နှင့်အညီ နိုင်ငံခြားသုံးငွေ
          ဝယ်ယူခြင်း၊ ရောင်းချခြင်းများကို ဆောင်ရွက်ပေးလျက်ရှိပါသည်။
        </p>
        <ul className="list-disc pl-5 space-y-1.5 ">
          <li>
            ပညာတော်သင်စရိတ်များအတွက် ပြည်ပသို့ ငွေလွှဲပြောင်းခြင်းစရိတ်များ
          </li>
          <li>ပြည်ပဆေးကုသခြင်းဆိုင်ရာ ကိစ္စရပ်များအတွက် လွှဲပြောင်းပေးခြင်း</li>
          <li>
            နိုင်ငံခြားသို့ ထွက်ခွာမည့်ခရီးသွားများအတွက်
            အသေးသုံးငွေသားရောင်းချပေးခြင်း
          </li>
        </ul>
        <p>
          အသေးစိတ်သိရှိလိုပါက နီးစပ်ရာဘဏ်ခွဲများ သို့မဟုတ်
          ဟော့လိုင်းနံပါတ်များသို့ ဆက်သွယ်မေးမြန်း စုံစမ်းနိုင်ပါသည်။
        </p>
        <ul className="list-disc pl-5 space-y-1.5">
          <li>
            မြန်မာအရှေ့တိုင်းဘဏ် (MOB) ရုံးချုပ်ဘဏ်ခွဲ၊ (ဖုန်း ၀၁-၈၂၄၆၅၉၄၊
            ၀၁-၈၂၄၆၅၉၅၊ ၀၁-၈၂၄၆၅၉၆)
          </li>
          <li>
            မြန်မာအရှေ့တိုင်းဘဏ် (MOB) ရုံးချုပ်ဘဏ်ခွဲ၊ (ဖုန်း ၀၁-၈၂၄６၅၉၄၊
            ၀၁-၈၂၄၆၅၉၅၊ ၀၁-၈၂၄၆၅၉၆)
          </li>
          <li>
            မြန်မာအရှေ့တိုင်းဘဏ် (MOB) ရုံးချုပ်ဘဏ်ခွဲ၊ (ဖုန်း ၀၁-၈၂၄၆၅၉၄၊
            ၀၁-၈၂၄၆၅၉၅၊ ၀၁-၈၂၄၆၅၉၆)
          </li>
          <li>
            မြန်မာအရှေ့တိုင်းဘဏ် (MOB) ရုံးချုပ်ဘဏ်ခွဲ၊ (ဖုန်း ၀၁-၈၂၄၆၅၉၄၊
            ၀၁-၈၂၄၆၅၉၅၊ ၀၁-၈၂၄၆၅၉၆)
          </li>
        </ul>
      </div>

      {/* Comment Area Section */}
      <div className="my-12">
        <div className="text-center mb-8">
          <h3 className="text-2xl font-bold text-slate-900">Write a comment</h3>
          <p className="text-xs text-slate-900 mt-1">
            Leave a comment about your experience.
          </p>
        </div>

        <form
          onSubmit={(e) => e.preventDefault()}
          className="space-y-4 lg:mx-20">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <input
              type="text"
              placeholder="Your Name"
              className="w-full border border-slate-200 px-4 py-2.5 text-xs focus:outline-none focus:border-red-700 bg-slate-50/50 rounded-3xl"
            />
            <input
              type="email"
              placeholder="Your Email"
              className="w-full border border-slate-200 px-4 py-2.5 text-xs focus:outline-none focus:border-red-700 bg-slate-50/50 rounded-3xl"
            />
          </div>
          <input
            type="text"
            placeholder="Subject"
            className="w-full border border-slate-200 px-4 py-2.5 text-xs focus:outline-none focus:border-red-700 bg-slate-50/50 rounded-3xl"
          />
          <textarea
            rows="4"
            placeholder="Your Message"
            className="w-full border border-slate-200 px-4 py-2.5 text-xs focus:outline-none focus:border-red-700 bg-slate-50/50 rounded-3xl"></textarea>

          <div className="text-center">
            <button
              type="submit"
              className="bg-red-850 hover:bg-red-900 bg-[#72091c] text-white text-xs font-bold tracking-widest px-8 py-3 transition shadow-sm uppercase rounded-3xl">
              Submit
            </button>
          </div>
        </form>
      </div>

      {/* Similar News Footer Grid */}
      <div className=" pt-10 mt-12">
        <p className="text-xl font-semibold pb-2 border-b text-slate-900 tracking-wider uppercase mb-6">
          Similar News
        </p>
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          {MOCK_PROMOTIONS.filter((p) => p.id !== selectedPromo.id)
            .slice(0, 3)
            .map((similarPromo) => (
              <div
                key={similarPromo.id}
                onClick={() => handleSelectPromo(similarPromo.id)}
                className="group cursor-pointer">
                <div className="relative bg-slate-100 aspect-[16/10] overflow-hidden rounded-sm mb-2 border border-slate-200">
                  <img
                    src={similarPromo.image}
                    alt="Similar Preview"
                    className="w-full h-full object-cover group-hover:scale-105 transition duration-300"
                  />
                </div>
                <h5 className="text-xs font-bold text-slate-800 line-clamp-2 leading-snug group-hover:text-[#72091c] transition">
                  {similarPromo.title}
                </h5>
                <span className="text-[10px] text-slate-600 block mt-1">
                  {similarPromo.date}
                </span>
              </div>
            ))}
        </div>
      </div>
    </div>
  );
};

export default PromotionDetail;
