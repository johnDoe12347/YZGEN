const BASE_URL = import.meta.env.VITE_BASE_URL;

const api = async (
  endpoint: string,
  method: string = "GET",
  body: any = null
) => {
  const token = localStorage.getItem("token");

  const headers: HeadersInit = {
    Accept: "application/json",
  };

  if (token) {
    headers["Authorization"] = `Bearer ${token}`;
  }

  const config: RequestInit = {
    method,
    headers,
  };

  if (body && method !== "GET") {
    if (body instanceof FormData) {
      config.body = body; 
    } else {
      headers["Content-Type"] = "application/json";
      config.body = JSON.stringify(body);
    }
  }

  const response = await fetch(`${BASE_URL}${endpoint}`, config);

  let data;
  try {
    data = await response.json();
  } catch {
    data = { message: "Server Error" };
  }

  if (response.status === 401) {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    window.location.href = "/login";
  }

  if (!response.ok || (data && data.success === false)) {
    throw data; 
  }

  return data;
};

export default api;