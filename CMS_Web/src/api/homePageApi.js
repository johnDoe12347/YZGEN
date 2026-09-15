import { apiClient } from "./apiClient"

const homePageApi={
    getHomePageData:async(params)=>{
        const res=await apiClient.get("/")
    }
}