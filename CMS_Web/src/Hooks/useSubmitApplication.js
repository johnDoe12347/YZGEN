import { useMutation } from "@tanstack/react-query";
import { menuApi } from "../api/menuApi";

export const useSubmitApplication = () => {
  return useMutation({
    mutationFn: (formData) => menuApi.submitApplication(formData),
   
    onError: (error) => {
      console.error("Full Server Error Response:", error.response?.data);

      const serverData = error.response?.data;

      // If the server returns standard Laravel validation errors (e.g., { errors: { field: ["Error message"] } })
      if (serverData?.errors) {
        const errorMessages = Object.values(serverData.errors)
          .flat()
          .join("\n");
        alert(`Validation Failed:\n${errorMessages}`);
      } else if (serverData?.message) {
        alert(serverData.message);
      } else {
        alert("An unknown validation error occurred on the server.");
      }
    },
  });
};
