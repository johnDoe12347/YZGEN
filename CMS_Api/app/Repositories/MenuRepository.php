<?php

namespace App\Repositories;
use App\Interfaces\IMenuRepository;
use App\Models\MenuModel;

class MenuRepository implements IMenuRepository
{
    public function getAll()
    {
        return MenuModel::where('is_delete', 0)->orderBy('sort_order', 'asc')->get();
    }

    public function getById($id)
    {
        return MenuModel::where('id', $id)->where('is_delete', 0)->first();
    }

    public function dropdownMenu()
    {
        return MenuModel::where('is_delete',0)->where('is_left_menu',0)->select('id','name_en')->get();
    }

    public function dropdownMenuforPermissionRole()
    {
        return MenuModel::where('is_delete',0)->where('is_left_menu',1)->select('id','name_en')->get();
    }

    public function create(array $data)
    {
        $menu =MenuModel::create($data);
        return $menu->fresh();
    }

    public function update($id, array $data)
    {
        $menu = MenuModel::where('id', $id)->where('is_delete', 0)->first();
        if ($menu) {
            $menu->update($data);
            return $menu;
        }
        return null;
    }

    public function delete($id)
    {
        $menu = MenuModel::where('id', $id)->where('is_delete', 0)->first();
        if(!$menu){
            return[
                'success' => false,
                'message' => 'Menu not found.'
            ];
        }

        if($menu->menuItems()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu because it is referenced by menu items.'
            ];
        }

        if($menu->jobCareers()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu because it is referenced by Job Careers.'
            ];
        }

        if($menu->pages()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu because it is referenced by pages.'
            ];
        }

        if($menu->posts()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu because it is referenced by posts.'
            ];
        }

        if($menu->permissionRole()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu because it is referenced by Permission Role.'
            ];
        }

        if($menu->permission()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu because it is referenced by Permission.'
            ];
        }

        if($menu->menuRole()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu because it is referenced by Menu Role.'
            ];
        }

        if($menu->document()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu because it is referenced by document.'
            ];
        }

        MenuModel::where('is_delete', 1)
            ->where(function ($query) use ($menu) {
                $query->where('name_en', $menu->name_en)
                    ->orWhere('slug', $menu->slug)
                    ->orWhere('sort_order', $menu->sort_order);

                if ($menu->name_my) {
                    $query->orWhere('name_my', $menu->name_my);
                }

                if ($menu->name_ch) {
                    $query->orWhere('name_ch', $menu->name_ch);
                }
            })
            ->forceDelete();

        
            $menu->is_delete = true;
            $menu->deleted_at = now();
            $menu->save();
        
            return [
                'success' => true,
                'message' => 'Menu deleted successfully.'
            ];
    }

    public function getMenuByLng($lng)
    {
        return MenuModel::where('is_delete', 0)->where('is_left_menu',0)->get();
    }

    public function getAllMenuChildMenuItem()
    {
        return MenuModel::where('is_delete', 0)->orderBy('sort_order','asc')->with(['menuItems' => function ($query) {
                $query->where('is_delete', 0)
                    ->orderBy('sort_order', 'asc');
            }])
            ->orderBy('id', 'asc')
            ->get();
    }

    public function getAllMenuChildMenuItemByLng($lng)
    {
        $menus = MenuModel::where('is_delete', 0)
            ->where('status', 'published')
            ->orderBy('sort_order', 'asc')
            ->where('is_show_on_footer', 0)
            ->with([
                'menuItems' => function ($query) use ($lng) {
                    $query->where('is_delete', 0)
                        ->where('status', 'published')
                        ->where('is_show_on_footer', 0)
                        ->select('id','menu_id','parent_id','route_url','icon_class_name','sort_order',
                        'is_show_on_home','template_no','title_en','title_my','title_ch','menu_item_group_en','menu_item_group_my','menu_item_group_ch'
                        ,'footer_sort_order','is_show_on_footer')
                        ->orderBy('sort_order', 'asc');
                },
                'pages' => function ($query) {
                $query->where('is_delete', 0)
                    ->where('status', 'published')
                    ->where('category_id', 36)
                    ->select([
                        'id',
                        'menu_id',
                        'menu_item_id',
                        'category_id',
                        'slug',
                        'route_url',
                        'status',
                        'is_show_on_home',
                        'template_no',
                        'sort_order',
                        'is_replace_preview',
                        'created_at',
                        'bg_color',
                        'featured_mobile_image_left',
                        'featured_mobile_image_right',
                        'featured_desktop_image_left',
                        'featured_desktop_image_right',
                        'video_url',
                        'youtube_video_url',
                        'title_en',
                        'title_my',
                        'title_ch',
                        'content_en',
                        'content_my',
                        'content_ch',
                        'short_description_en',
                        'short_description_my',
                        'short_description_ch',
                    ])
                    ->orderBy('sort_order', 'asc');
            },
                'jobCareers' => function ($query) {
                    $query->where('is_delete', 0)
                        ->select(
                            'id', 'menu_id', 'branch_id', 
                            'job_title_en', 'job_title_my', 
                            'job_type', 'job_position', 'valid_from', 'valid_to','salary_status_en','salary_status_my'
                        );
                },
                'jobCareers.branch' => function ($query) {
                    $query->select('id', 'name_en', 'name_my','name_ch', 'city_id'); 
                },
                'jobCareers.branch.city' => function ($query) {
                    $query->select('id', 'name_en','name_my'); 
                }
            ])
            ->orderBy('id', 'asc')
            ->get();

        return $menus;
    }

    public function getAllMenuChildMenuItemFooterByLng($lng)
    {
        $menus = MenuModel::where('is_delete', 0)
            ->where('status', 'published')
            ->orderBy('footer_sort_order', 'asc')
            ->where('is_show_on_footer', 1)
            ->with([
                'menuItems' => function ($query) use ($lng) {
                    $query->where('is_delete', 0)
                        ->where('status', 'published')
                        ->where('is_show_on_footer', 1)
                        ->select('id','menu_id','parent_id','route_url','icon_class_name','sort_order',
                        'is_show_on_home','template_no','title_en','title_my','title_ch','menu_item_group_en','menu_item_group_my','menu_item_group_ch'
                        ,'footer_sort_order','is_show_on_footer')
                        ->orderBy('footer_sort_order', 'asc');
                },
                'jobCareers' => function ($query) {
                    $query->where('is_delete', 0)
                        ->select(
                            'id', 'menu_id', 'branch_id', 
                            'job_title_en', 'job_title_my', 
                            'job_type', 'job_position', 'valid_from', 'valid_to','salary_status_en','salary_status_my'
                        );
                },
                'jobCareers.branch' => function ($query) {
                    $query->select('id', 'name_en', 'name_my','name_ch', 'city_id'); 
                },
                'jobCareers.branch.city' => function ($query) {
                    $query->select('id', 'name_en','name_my'); 
                }
            ])
            ->orderBy('id', 'asc')
            ->get();

        return $menus;
    }

    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }

}