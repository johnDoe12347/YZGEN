import axios from "axios";
import { config } from "../../env.config";
const apiUrl = config.VITE_API;
export const apiClient = axios.create({
  baseURL: apiUrl,
  headers: {
    "Content-Type": "application/json",
  },
});
