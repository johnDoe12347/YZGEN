import React, { useMemo } from "react";
import { useHeadOffice } from "../../Hooks/useHeadOffice";
import { config } from "../../../env.config";

const ICON_MAPPING = {
  address: { src: "contactImg/icon1.svg", alt: "map logo" },
  email: { src: "contactImg/icon3.svg", alt: "email logo" },
  phone: {
    src: "contactImg/icon2.svg",
    alt: "phone logo",
    extraClasses: "whitespace-nowrap",
  },
  hours: { src: "contactImg/icon5.svg", alt: "opening hours logo" },
  fax: { src: "contactImg/icon4.svg", alt: "fax logo" },
};
const google_map_src_default_url = config.VITE_GOOGLE_MAP_DEFAULT_URLS;
export default function ContactDetails() {
  // Use direct head office API query hook
  const { data: headOffice, isLoading, isError } = useHeadOffice();
  console.log(headOffice, "head office");
  const contactDetails = useMemo(() => {
    if (!headOffice) return [];

    // Map backend properties directly from the headOffice API response
    return [
      {
        id: "head-office",
        title: "Head Office Location",
        content: headOffice.address || "Address not provided",
        iconSrc: ICON_MAPPING.address.src,
        iconAlt: ICON_MAPPING.address.alt,
      },
      {
        id: "email",
        title: "Email Address",
        content: headOffice.department?.email || "No email available",
        iconSrc: ICON_MAPPING.email.src,
        iconAlt: ICON_MAPPING.email.alt,
      },
      {
        id: "phone",
        title: "Phone Number",
        content: headOffice.phone_numbers || "No phone available",
        iconSrc: ICON_MAPPING.phone.src,
        iconAlt: ICON_MAPPING.phone.alt,
        extraClasses: ICON_MAPPING.phone.extraClasses,
      },
      {
        id: "hours",
        title: "Opening Hour",
        content: headOffice.opening_hours || "No hours specified",
        iconSrc: ICON_MAPPING.hours.src,
        iconAlt: ICON_MAPPING.hours.alt,
      },
      {
        id: "fax",
        title: "Extension / Phone",
        content:
          headOffice.department?.extension_phone || "No extension available",
        iconSrc: ICON_MAPPING.fax.src,
        iconAlt: ICON_MAPPING.fax.alt,
      },
    ];
  }, [headOffice]);

  // Loading Skeleton / State
  if (isLoading) {
    return (
      <div className="bg-nude p-6 sm:p-8 md:p-12 text-center text-gray-500">
        Loading head office contact details...
      </div>
    );
  }

  // Error / Empty State
  if (isError || !headOffice || contactDetails.length === 0) {
    return (
      <div className="bg-nude p-6 sm:p-8 md:p-12 text-center text-gray-500">
        Could not load head office contact details at this time.
      </div>
    );
  }

  // Generate dynamic map URL from latitude & longitude
  const mapSrc =
    headOffice?.latitude && headOffice?.longitude
      ? `https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d15280.11380077902!2d96.14381995541991!3d16.775260100000008!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x30c1955782eccb19%3A0x9b863fe57d36d8a9!2sMOB%20Head%20Office!5e0!3m2!1sen!2smm!4v1785228871787!5m2!1sen!2smm`
      : "contactImg/mapImg.svg";

  return (
    <div className="bg-nude p-6 sm:p-8 md:p-12">
      <div className="cusContainer mx-auto grid grid-cols-1 lg:grid-cols-12 gap-8 items-start">
        {/* Left Column: Map Container */}
        <div className="lg:col-span-7 w-full h-[280px] sm:h-[350px] rounded-2xl overflow-hidden shadow-sm">
          {mapSrc.includes("embed") ? (
            <iframe
              title="Head Office Location Map"
              src={
                headOffice.embed_map_src ||
                google_map_src_default_url.embed_map_src_url
              }
              className="w-full h-full border-0"
              allowFullScreen=""
              loading="lazy"
              referrerPolicy="no-referrer-when-downgrade"
            />
          ) : (
            <img
              src={mapSrc}
              alt="Head Office map mockup representation"
              className="w-full h-full object-cover"
            />
          )}
        </div>

        {/* Right Column: Contact Grid */}
        <div className="lg:col-span-5 grid grid-cols-1 sm:grid-cols-2 gap-x-8 gap-y-6 pt-2">
          {contactDetails.map((item) => (
            <div key={item.id} className="flex items-start gap-4">
              {/* Icon Wrapping */}
              <div className="mt-0.5 shrink-0">
                <img
                  src={item.iconSrc}
                  alt={item.iconAlt}
                  className="w-6 h-6 object-contain"
                />
              </div>

              {/* Text Block */}
              <div>
                <h3 className="text-[15px] font-bold text-[#0F2942] mb-1">
                  {item.title}
                </h3>
                <p
                  className={`text-sm text-[#5C524A] leading-relaxed ${
                    item.extraClasses || ""
                  }`}>
                  {item.content}
                </p>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
