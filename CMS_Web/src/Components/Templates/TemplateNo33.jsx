import React from "react";
import { useNavigate } from "react-router-dom";

const TemplateNo33 = ({ blockData, blockDataArray }) => {
  const navigate = useNavigate();
  const activeBlock = blockData || (blockDataArray && blockDataArray[0]);
  if (!activeBlock) return null;
  const postsData = activeBlock?.posts || [];
  const leftPost = postsData[0];
  const rightPost = postsData[1];

  return (
    <>
      <div className="w-full min-h-[500px] flex flex-col lg:flex-row text-white">
        {/* LEFT PANEL: Dark Gray "Ready to Get Started?" */}
        <div className="w-full lg:w-[35%] bg-[#3A3B3C] p-8 md:p-12 xl:p-16 flex flex-col justify-between">
          <div className="space-y-4 max-w-sm">
            <span 
              className="text-[#E5A93B] text-[10px] md:text-xs font-bold tracking-widest uppercase block"
              dangerouslySetInnerHTML={{ 
                __html: leftPost?.sub_title || activeBlock?.category?.name || "Reach Out to Us" 
              }}
            />
            <h2 
              className="text-3xl md:text-4xl font-semibold tracking-tight leading-tight"
              dangerouslySetInnerHTML={{ 
                __html: leftPost?.title || "Ready to Get Started? Apply Now or Contact Us." 
              }}
            />
            <p 
              className="text-xs md:text-sm text-gray-300 font-medium leading-relaxed dynamic-content"
              dangerouslySetInnerHTML={{ 
                __html: leftPost?.short_description || "The bank account that provides flexible access with more ways to bank" 
              }}
            />
          </div>

          <div className="mt-8 lg:mt-0">
            <button 
              onClick={() => {
                if (leftPost) navigate(`/post-detail/${leftPost.id}`, { state: leftPost });
              }}
              className="bg-[#8A061A] hover:bg-[#6F0413] transition-colors text-white font-bold text-xs md:text-sm py-3 px-8 rounded-xs tracking-wider uppercase shadow-md"
            >
              {leftPost?.button_text || "Apply Now"}
            </button>
          </div>
        </div>

        {/* RIGHT PANEL: Deep Crimson "Customer Service and Support" */}
        <div className="w-full lg:w-[65%] bg-[#6B0311] p-8 md:p-12 xl:p-16 flex flex-col md:flex-row justify-between gap-12">
          {/* Support Call-to-action text column */}
          <div className="w-full md:w-[45%] flex flex-col justify-between">
            <div className="space-y-4">
              <span 
                className="text-gray-300 text-[10px] md:text-xs font-semibold tracking-widest uppercase block"
                dangerouslySetInnerHTML={{ 
                  __html: rightPost?.sub_title || "Contact Us" 
                }}
              />
              <h2 
                className="text-3xl md:text-4xl font-semibold tracking-tight leading-tight"
                dangerouslySetInnerHTML={{ 
                  __html: rightPost?.title || "Customer Service and Support ." 
                }}
              />
              <p 
                className="text-xs md:text-sm text-gray-300 font-medium leading-relaxed dynamic-content"
                dangerouslySetInnerHTML={{ 
                  __html: rightPost?.short_description || "Contact us for answers to all of your banking questions." 
                }}
              />
            </div>

            <div className="mt-8 md:mt-0">
              <button 
                onClick={() => {
                  if (rightPost) navigate(`/post-detail/${rightPost.id}`, { state: rightPost });
                }}
                className="bg-white hover:bg-gray-100 text-[#6B0311] transition-colors font-bold text-xs md:text-sm py-3 px-8 rounded-xs tracking-wider uppercase shadow-md"
              >
                {rightPost?.button_text || "Contact Us"}
              </button>
            </div>
          </div>

          {/* Map & Office Detail Location info column */}
          <div className="w-full md:w-[50%] flex flex-col space-y-6">
            {/* Map Preview Image Placeholder */}
            <div className="w-full h-48 md:h-52 overflow-hidden rounded-xs shadow-md border border-white/10">
              <img
                src={rightPost?.featured_desktop_image || rightPost?.featured_mobile_image || "/ASImg/map.png"}
                alt="Head Office Map"
                className="w-full h-full object-cover"
              />
            </div>

            {/* Contact Directory Metadata — pulling customized strings from content body if applicable */}
            <div className="space-y-4 text-xs md:text-sm tracking-wide">
              <div>
                <h4 className="font-bold text-sm text-white mb-1">
                  Head Office
                </h4>
                <p 
                  className="text-gray-300 font-light leading-relaxed dynamic-content"
                  dangerouslySetInnerHTML={{ 
                    __html: rightPost?.content || "No.(166/168), Pansodan Street Kyauktada Township,<br />Yangon, Myanmar." 
                  }}
                />
              </div>

              <div>
                <h4 className="font-medium text-white text-xs uppercase mb-0.5">
                  Email
                </h4>
                <a
                  href={`mailto:${rightPost?.email || "info@mobmyanmar.com"}`}
                  className="hover:underline text-white font-semibold"
                  dangerouslySetInnerHTML={{ __html: rightPost?.email || "info@mobmyanmar.com" }}
                />
              </div>

              <div>
                <h4 className="font-medium text-white text-xs uppercase mb-0.5">
                  Call us on
                </h4>
                <p 
                  className="text-white font-semibold tracking-wider"
                  dangerouslySetInnerHTML={{ __html: rightPost?.phone || "+95 1 246594, 246595, 246596" }}
                />
              </div>
            </div>
          </div>
        </div>
      </div>
    </>
  );
};

export default TemplateNo33;