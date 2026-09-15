<?php

namespace App\Repositories;
use App\Interfaces\IGlobalSearchRepository;
use App\Models\PageModel;
use App\Models\PostModel;
use App\Models\CategoryModel;
use App\Models\TagModel;
use App\Models\DocumentModel;
use App\Models\FaqModel;
use App\Models\BannerModel;
use App\Models\JobCareerModel;
use App\Models\BranchModel;
use Illuminate\Database\Eloquent\Builder;

class GlobalSearchRepository implements IGlobalSearchRepository
{
    public function search(string $keyword, ?string $lng = null, ?string $type = null)
    {
        $keyword = trim($keyword);
        $query = strtolower($keyword);

        $results = [
            'pages' => $this->searchPages($query, $lng, $type),
            'posts' => $this->searchPosts($query, $lng, $type),
            'categories' => $this->searchCategories($query, $lng, $type),
            'tags' => $this->searchTags($query, $lng, $type),
            'documents' => $this->searchDocuments($query, $lng, $type),
            'job_careers' => $this->searchJobCareers($query, $lng, $type),
            'branches' => $this->searchBranches($query, $lng, $type),
            'banners' => $this->searchBanners($query, $lng, $type),
            'faqs' => $this->searchFaqs($query, $lng, $type),
        ];

        return $results;
    }

    protected function searchPages(string $keyword, ?string $lng, ?string $type)
    {
        return PageModel::query()
            ->where('is_delete', 0)
            ->where('status', 'published')
            ->when($type === 'page', function (Builder $query) use ($keyword) {
                $query->where('slug', 'like', "%{$keyword}%");
            })
            ->where(function (Builder $query) use ($keyword) {
                $query->where('title_en', 'like', "%{$keyword}%")
                    ->orWhere('title_my', 'like', "%{$keyword}%")
                    ->orWhere('title_ch', 'like', "%{$keyword}%")
                    ->orWhere('content_en', 'like', "%{$keyword}%")
                    ->orWhere('content_my', 'like', "%{$keyword}%")
                    ->orWhere('content_ch', 'like', "%{$keyword}%");
            })
            ->take($this->getSearchLimit())
            ->get();
    }

    protected function searchPosts(string $keyword, ?string $lng, ?string $type)
    {
        return PostModel::query()
            ->where('is_delete', 0)
            ->where('status', 'published')
            ->when($type === 'post', function (Builder $query) use ($keyword) {
                $query->where('slug', 'like', "%{$keyword}%");
            })
            ->where(function (Builder $query) use ($keyword) {
                $query->where('title_en', 'like', "%{$keyword}%")
                    ->orWhere('title_my', 'like', "%{$keyword}%")
                    ->orWhere('title_ch', 'like', "%{$keyword}%")
                    ->orWhere('content_en', 'like', "%{$keyword}%")
                    ->orWhere('content_my', 'like', "%{$keyword}%")
                    ->orWhere('content_ch', 'like', "%{$keyword}%")
                    ->orWhere('tag', 'like', "%{$keyword}%");
            })
            ->take($this->getSearchLimit())
            ->get();
    }

    protected function searchCategories(string $keyword, ?string $lng, ?string $type)
    {
        return CategoryModel::query()
            ->where('is_delete', 0)
            ->when($type === 'category', function (Builder $query) use ($keyword) {
                $query->where('slug', 'like', "%{$keyword}%");
            })
            ->where(function (Builder $query) use ($keyword) {
                $query->where('name_en', 'like', "%{$keyword}%")
                    ->orWhere('name_my', 'like', "%{$keyword}%")
                    ->orWhere('name_ch', 'like', "%{$keyword}%")
                    ->orWhereRaw('LOWER(JSON_UNQUOTE(JSON_EXTRACT(short_description, "$.en"))) LIKE ?', ["%{$keyword}%"])
                    ->orWhereRaw('LOWER(JSON_UNQUOTE(JSON_EXTRACT(short_description, "$.my"))) LIKE ?', ["%{$keyword}%"])
                    ->orWhereRaw('LOWER(JSON_UNQUOTE(JSON_EXTRACT(short_description, "$.ch"))) LIKE ?', ["%{$keyword}%"])
                    ->orWhereRaw('LOWER(JSON_UNQUOTE(short_description)) LIKE ?', ["%{$keyword}%"]);
            })
            ->take($this->getSearchLimit())
            ->get();
    }

    protected function searchTags(string $keyword, ?string $lng, ?string $type)
    {
        return TagModel::query()
            ->where('is_delete', 0)
            ->where('tag', 'like', "%{$keyword}%")
            ->with(['post', 'category'])
            ->take(50)
            ->get();
    }

    protected function searchDocuments(string $keyword, ?string $lng, ?string $type)
    {
        return DocumentModel::query()
            ->where('is_delete', 0)
            ->where('status', 'published')
            ->when($type === 'document', function (Builder $query) use ($keyword) {
                $query->where('file_path', 'like', "%{$keyword}%");
            })
            ->where(function (Builder $query) use ($keyword) {
                $query->where('title_en', 'like', "%{$keyword}%")
                    ->orWhere('title_my', 'like', "%{$keyword}%")
                    ->orWhere('title_ch', 'like', "%{$keyword}%")
                    ->orWhere('content_en', 'like', "%{$keyword}%")
                    ->orWhere('content_my', 'like', "%{$keyword}%")
                    ->orWhere('content_ch', 'like', "%{$keyword}%");
            })
            ->take($this->getSearchLimit())
            ->get();
    }

    protected function searchJobCareers(string $keyword, ?string $lng, ?string $type)
    {
        return JobCareerModel::query()
            ->where('is_delete', 0)
            ->when($type === 'jobcareer', function (Builder $query) use ($keyword) {
                $query->where('job_title_en', 'like', "%{$keyword}%");
            })
            ->where(function (Builder $query) use ($keyword) {
                $query->where('job_title_en', 'like', "%{$keyword}%")
                    ->orWhere('job_title_my', 'like', "%{$keyword}%")
                    ->orWhere('job_description_en', 'like', "%{$keyword}%")
                    ->orWhere('job_description_my', 'like', "%{$keyword}%")
                    ->orWhere('job_requirement_en', 'like', "%{$keyword}%")
                    ->orWhere('job_requirement_my', 'like', "%{$keyword}%");
            })
            ->with(['category', 'branch', 'department'])
            ->take($this->getSearchLimit())
            ->get();
    }

    protected function searchBranches(string $keyword, ?string $lng, ?string $type)
    {
        return BranchModel::query()
            ->where('is_delete', 0)
            ->where('status', 'published')
            ->when($type === 'branch', function (Builder $query) use ($keyword) {
                $query->where('name_en', 'like', "%{$keyword}%");
            })
            ->where(function (Builder $query) use ($keyword) {
                $query->where('name_en', 'like', "%{$keyword}%")
                    ->orWhere('name_my', 'like', "%{$keyword}%")
                    ->orWhere('name_ch', 'like', "%{$keyword}%")
                    ->orWhere('address_en', 'like', "%{$keyword}%")
                    ->orWhere('address_my', 'like', "%{$keyword}%")
                    ->orWhere('address_ch', 'like', "%{$keyword}%");
            })
            ->with(['city', 'township'])
            ->take(20)
            ->get();
    }

    protected function searchBanners(string $keyword, ?string $lng, ?string $type)
    {
        return BannerModel::query()
            ->where('is_delete', 0)
            ->where('status', 'published')
            ->when($type === 'banner', function (Builder $query) use ($keyword) {
                $query->where('link_uri', 'like', "%{$keyword}%");
            })
            ->where(function (Builder $query) use ($keyword) {
                $query->where('title_en', 'like', "%{$keyword}%")
                    ->orWhere('title_my', 'like', "%{$keyword}%")
                    ->orWhere('title_ch', 'like', "%{$keyword}%")
                    ->orWhere('content_en', 'like', "%{$keyword}%")
                    ->orWhere('content_my', 'like', "%{$keyword}%")
                    ->orWhere('content_ch', 'like', "%{$keyword}%")
                    ->orWhere('short_description_en', 'like', "%{$keyword}%")
                    ->orWhere('short_description_my', 'like', "%{$keyword}%")
                    ->orWhere('short_description_ch', 'like', "%{$keyword}%");
            })
            ->with(['page'])
            ->take(20)
            ->get();
    }

    protected function searchFaqs(string $keyword, ?string $lng, ?string $type)
    {
        return FaqModel::query()
            ->where('is_delete', 0)
            ->when($type === 'faq', function (Builder $query) use ($keyword) {
                $query->where('reference_url', 'like', "%{$keyword}%");
            })
            ->where(function (Builder $query) use ($keyword) {
                $query->whereRaw('LOWER(JSON_UNQUOTE(JSON_EXTRACT(question, "$.en"))) LIKE ?', ["%{$keyword}%"])
                    ->orWhereRaw('LOWER(JSON_UNQUOTE(JSON_EXTRACT(question, "$.my"))) LIKE ?', ["%{$keyword}%"])
                    ->orWhereRaw('LOWER(JSON_UNQUOTE(JSON_EXTRACT(question, "$.ch"))) LIKE ?', ["%{$keyword}%"])
                    ->orWhereRaw('LOWER(JSON_UNQUOTE(JSON_EXTRACT(answer, "$.en"))) LIKE ?', ["%{$keyword}%"])
                    ->orWhereRaw('LOWER(JSON_UNQUOTE(JSON_EXTRACT(answer, "$.my"))) LIKE ?', ["%{$keyword}%"])
                    ->orWhereRaw('LOWER(JSON_UNQUOTE(JSON_EXTRACT(answer, "$.ch"))) LIKE ?', ["%{$keyword}%"])
                    ->orWhereRaw('LOWER(JSON_UNQUOTE(question)) LIKE ?', ["%{$keyword}%"])
                    ->orWhereRaw('LOWER(JSON_UNQUOTE(answer)) LIKE ?', ["%{$keyword}%"]);
            })
            ->with(['category', 'menu', 'menuItem'])
            ->take($this->getSearchLimit())
            ->get();
    }

    protected function getSearchLimit(): int
    {
        return (int) env('SEARCH_QUERY_TAKE_COUNT', 50);
    }
}
