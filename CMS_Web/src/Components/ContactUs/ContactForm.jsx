import React, { useState } from "react";
import { useCreateInquiry } from "../../Hooks/useCreateInquiry";
import { useDepartments } from "../../Hooks/useDepartment";
import Label from "../shares/Label";
import Swal from "sweetalert2";
import { FaArrowRight, FaChevronDown } from "react-icons/fa6";

export default function ContactForm() {
  const { data, isLoading } = useDepartments();
  // console.log("Departments API:", data);
  const departments = data?.data ?? data ?? [];
  const [formData, setFormData] = useState({
    contact_name: "",
    contact_email: "",
    phone: "",
    subject: "",
    message: "",
    department_id: "",
  });

  // Initialize your custom mutation hook with lifecycle callbacks
  const { mutate, isPending } = useCreateInquiry({
    onSuccess: async () => {
      await Swal.fire({
        icon: "success",
        title: "Success!",
        text: "Inquiry sent successfully!",
        confirmButtonColor: "#7A0616",
        confirmButtonText: "OK",
      });

      // Reset form
      setFormData({
        contact_name: "",
        contact_email: "",
        phone: "",
        subject: "",
        message: "",
        department_id: "",
      });
    },

    onError: (error) => {
      Swal.fire({
        icon: "error",
        title: "Failed",
        text:
          error?.response?.data?.message ||
          error?.message ||
          "Failed to send inquiry.",
        confirmButtonColor: "#7A0616",
        confirmButtonText: "OK",
      });
    },
  });

  const handleChange = (e) => {
    const { name, value } = e.target;

    setFormData((prev) => ({
      ...prev,
      [name]: name === "department_id" ? Number(value) : value,
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    const result = await Swal.fire({
      title: "Send Inquiry?",
      text: "Are you sure you want to send this inquiry?",
      icon: "question",
      showCancelButton: true,
      confirmButtonColor: "#7A0616",
      cancelButtonColor: "#6B7280",
      confirmButtonText: "Yes, Send",
      cancelButtonText: "Cancel",
    });

    if (!result.isConfirmed) return;

    mutate(formData);
  };
  return (
    <div className="min-h-screen bg-nude flex items-center justify-center p-4">
      <div className="w-full max-w-2xl p-6 sm:p-8">
        <h2 className="text-3xl font-bold text-[#0F2942] mb-8">Get In Touch</h2>

        <form onSubmit={handleSubmit} className="space-y-6">
          {/* Department (Optional based on your JSX, remove * if required) */}
          <div>
            <label
              htmlFor="department_id"
              className="block md:text-base text-sm font-bold text-[#4A3B32] mb-2">
              Service / Help Desk
            </label>

            <div className="relative flex items-center border border-gray-200 rounded-3xl px-4 py-3 bg-white shadow-sm">
              <select
                id="department_id"
                name="department_id"
                value={formData.department_id}
                onChange={handleChange}
                disabled={isLoading}
                className="w-full bg-transparent text-sm lg:text-base font-medium text-gray-600 focus:outline-none appearance-none cursor-pointer pr-8 disabled:opacity-50 disabled:cursor-not-allowed">
                <option value="">Select Service</option>

                {departments.map((item) => (
                  <option key={item.id} value={item.id}>
                    {item.name}
                  </option>
                ))}
              </select>

              <FaChevronDown className="text-gray-400 w-3 h-3 absolute right-3 pointer-events-none" />
            </div>
          </div>

          {/* Full Name */}
          <div>
            <label
              htmlFor="contact_name"
              className="block md:text-base text-sm font-bold text-[#4A3B32] mb-2">
              Full Name <span className="text-red-500 text-xl">*</span>
            </label>
            <input
              type="text"
              id="contact_name"
              name="contact_name"
              value={formData.contact_name}
              onChange={handleChange}
              className="w-full bg-white border border-gray-100 rounded-3xl py-3 px-4 shadow-sm focus:outline-none focus:ring-2 focus:ring-[#800A1D] transition"
              required
            />
          </div>

          {/* Email */}
          <div>
            <label
              htmlFor="contact_email"
              className="block md:text-base text-sm font-bold text-[#4A3B32] mb-2">
              Email <span className="text-red-500 text-xl">*</span>
            </label>
            <input
              type="email"
              id="contact_email"
              name="contact_email"
              value={formData.contact_email}
              onChange={handleChange}
              className="w-full bg-white border border-gray-100 rounded-3xl py-3 px-4 shadow-sm focus:outline-none focus:ring-2 focus:ring-[#800A1D] transition"
              required
            />
          </div>

          {/* Phone (Optional) */}
          <div>
            <label
              htmlFor="phone"
              className="block md:text-base text-sm font-bold text-[#4A3B32] mb-2">
              Phone Number <span className="text-red-500 text-xl">*</span>
            </label>
            <input
              type="tel"
              id="phone"
              name="phone"
              value={formData.phone}
              onChange={handleChange}
              className="w-full bg-white border border-gray-100 rounded-3xl py-3 px-4 shadow-sm focus:outline-none focus:ring-2 focus:ring-[#800A1D] transition"
            />
          </div>

          {/* Subject */}
          <div>
            <label
              htmlFor="subject"
              className="block md:text-base text-sm font-bold text-[#4A3B32] mb-2">
              Subject <span className="text-red-500 text-xl">*</span>
            </label>
            <input
              type="text"
              id="subject"
              name="subject"
              value={formData.subject}
              onChange={handleChange}
              className="w-full bg-white border border-gray-100 rounded-3xl py-3 px-4 shadow-sm focus:outline-none focus:ring-2 focus:ring-[#800A1D] transition"
              required
            />
          </div>

          {/* Message */}
          <div>
            <label
              htmlFor="message"
              className="block md:text-base text-sm font-bold text-[#4A3B32] mb-2">
              Message <span className="text-red-500 text-xl">*</span>
            </label>
            <textarea
              id="message"
              name="message"
              rows="6"
              value={formData.message}
              onChange={handleChange}
              className="w-full bg-white border border-gray-100 rounded-3xl py-3 px-4 shadow-sm focus:outline-none focus:ring-2 focus:ring-[#800A1D] transition resize-none"
              required
            />
          </div>

          {/* Submit Button */}
          <div className="pt-2">
            <button
              type="submit"
              disabled={isPending}
              className="bg-[#7A0616] hover:bg-[#5E030E] disabled:bg-gray-400 text-white cursor-pointer font-medium py-2.5 px-10 rounded-3xl flex justify-center gap-2 items-center transition duration-200">
              {isPending ? "Sending..." : "Send"}
              <FaArrowRight />
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
