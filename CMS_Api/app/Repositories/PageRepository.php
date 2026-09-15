<?php

namespace App\Repositories;
use App\Models\PageModel;
use App\Interfaces\IPageRepository;

class PageRepository implements IPageRepository
{
    public function getAllPages($menuId = null, $menuItem = null, $content = null, $title = null)
    {
        $query = PageModel::where('is_delete', 0);

        if ($menuId !== null) {
            $query->where('menu_id', $menuId);
        }

        if ($menuItem !== null) {
            $query->where('menu_item_id', $menuItem);
        }

        if ($content !== null) {
            $query->where('content', 'like', "%$content%");
        }

        if ($title !== null) {
            $query->where('title', 'like', "%$title%");
        }

        return $query->orderBy('sort_order', 'asc')->get();
    }

    public function dropdownPage()
    {
        return PageModel::where('is_delete',0)->select('id','title_en')->get();
    }

    public function getPageById($id)
    {
        return PageModel::where('id', $id)->where('is_delete', 0)->first();
    }

    public function createPage(array $data)
    {
        return PageModel::create($data)->fresh();
    }

    public function updatePage($id, array $data)
    {
        $page = PageModel::where('id', $id)->where('is_delete', 0)->first();
        if ($page) {
            $page->update($data);
            return $page;
        }
        return null;
    }

    public function deletePage($id)
    {
        $page = PageModel::where('id', $id)->where('is_delete', 0)->first();
        if (!$page) {
            return [
                'success' => false,
                'message' => 'Page not found.'
            ];
        }

        if ($page->banner()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Page because it is referenced by Banner.'
            ];
        }
        if ($page->formSchema()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Page because it is referenced by Form Schema.'
            ];
        }

        PageModel::where('is_delete', 1)
            ->where(function ($query) use ($page) {
                $query->where('sort_order', $page->sort_order);
            })
            ->forceDelete();

            $page->is_delete = 1;
            $page->deleted_at = now();
            $page->save();
        return [
            'success' => true,
            'message' => 'Page deleted successfully.'
        ];
    }

    public function getPageByLng($lng,$templateNo =null)
    {
        return PageModel::where('is_delete', 0)->where('is_show_on_home',1)->where('status', 'published')->get();
       
    }

    public function getPageByMenuItemId($menuItemId)
    {
            $query = PageModel::with(['menu', 'menuItem', 'banner'  => function($q) {
                $q->where('status', 'published')->where('is_delete', 0);
            }])
            ->where('status', 'published')
            ->with([
                'category' => function ($q) {
                    $q->where('is_delete', 0);
                },
                'loanCalculatorRules' => function ($q) {
                    $q->where('is_delete', 0);
                },
                'faqs' => function ($q) use ($menuItemId) {
                    $q->where('is_delete', 0)
                    ->where('menu_item_id', $menuItemId);
                },
                'bods' => function ($q) {
                    $q->where('is_delete', 0);
                },
                'documents' => function ($q) {
                    $q->where('status', 'published')
                    ->where('is_delete', 0);
                },
                'posts' => function ($q) use ($menuItemId) {
                    $q->where('status', 'published')->where('is_delete', 0)->orderBy('created_at', 'desc');
                    if (is_null($menuItemId) || strcasecmp($menuItemId, 'NULL') === 0) {
                        $q->whereNull('menu_item_id');
                    } else {
                        $q->where('menu_item_id', $menuItemId);
                    }
                },
                'banner' => function ($q) {
                    $q->where('status', 'published')
                    ->where('is_delete', 0);
                },
            ])
            ->where('is_delete', 0);

            if (strcasecmp($menuItemId,'NULL') === 0  || is_null($menuItemId)) {
                return $query->whereNull('menu_item_id')->where('is_show_on_home','1')->where('is_delete', 0)->orderBy('sort_order', 'asc')->get();
            }
            return $query->where('menu_item_id', $menuItemId)->where('is_delete', 0)->orderBy('sort_order', 'asc')->get();
    }

    public function getPageByMenuItemAndCategory($menuItemId, $categoryId, $lng = null)
    {
        $query = PageModel::with([
            'menu',
            'menuItem',
            'category' => function ($q) {
                $q->where('is_delete', 0);
            },
            'loanCalculatorRules' => function ($q) {
                $q->where('is_delete', 0);
            },
            'faqs' => function ($q) {
                $q->where('is_delete', 0);
            },
            'bods' => function ($q) {
                $q->where('is_delete', 0);
            },
            'documents' => function ($q) {
                $q->where('status', 'published')
                ->where('is_delete', 0);
            },
            'posts' => function ($q) {
                $q->where('status', 'published')
                ->where('is_delete', 0);
            },
            'banner' => function ($q) {
                $q->where('status', 'published')
                ->where('is_delete', 0);
            },
        ])
        ->where('status', 'published')
        ->where('is_delete', 0)
        ->where('category_id', $categoryId);

        if (strcasecmp((string)$menuItemId, 'null') === 0 || is_null($menuItemId)) {
            $query->whereNull('menu_item_id')
                ->where('is_show_on_home', 1);
        } else {
            $query->where('menu_item_id', $menuItemId);
        }

        return $query->orderBy('sort_order', 'asc')->get();
    }

    public function getByTemplateNo($templateNo, $lng=null)
    {
        return PageModel::where('is_delete', 0)
            ->where('is_show_on_home',1)
            ->where('status', 'published')
            ->where('template_no', $templateNo)
            ->with(['category','banner','loanCalculatorRules','bods','faqs','documents','posts'])
            ->orderBy('sort_order', 'asc')
            ->get();
    }

    public function getPageByMenuItemIdAndPublicPreview($menuItemId)
    {
        $allowedStatuses = ['published', 'preview'];

        $query = PageModel::with(['menu', 'menuItem', 'banner' => function($q) use ($allowedStatuses) {
            $q->whereIn('status', $allowedStatuses)
            ->where('is_delete', 0);
        }])
        ->whereIn('status', $allowedStatuses) 
        ->with([
                    'category' => function ($q) {
                    $q->where('is_delete', 0);
                },
                    'loanCalculatorRules' => function ($q) {
                    $q->where('is_delete', 0);
                },
                    'faqs' => function ($q) use ($menuItemId) {
                    $q->where('is_delete', 0)
                    ->where('menu_item_id', $menuItemId);
                },
                    'bods' => function ($q) {
                    $q->where('is_delete', 0);
                },
                    'documents' => function ($q) {
                    $q->where('status', 'published')
                    ->where('is_delete', 0);
                },
                    'posts' => function ($q) {
                    $q->where('status', 'published')
                    ->where('is_delete', 0);
                },
                    'banner' => function ($q) {
                    $q->where('status', 'published')
                    ->where('is_delete', 0);
                },
            ])
            ->where('is_delete', 0);

            if (strcasecmp($menuItemId,'NULL') === 0  || is_null($menuItemId)) {
                return $query->whereNull('menu_item_id')->where('is_show_on_home','1')->where('is_replace_preview','0')->where('is_delete', 0)->orderBy('sort_order', 'asc')->get();
            }
            return $query->where('menu_item_id', $menuItemId)->where('is_delete', 0)->where('is_replace_preview','0')->orderBy('sort_order', 'asc')->get();
    }
}