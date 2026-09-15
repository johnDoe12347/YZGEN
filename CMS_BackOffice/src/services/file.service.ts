import api from "./api";

export const fileService = {
  remove: (data: {
    id: number;
    module: string;
    column: string;
  }) =>
    api("/file-utility/remove-by-pk-file-id", "POST", data),
};