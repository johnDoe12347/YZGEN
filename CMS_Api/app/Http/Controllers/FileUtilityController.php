<?php

namespace App\Http\Controllers;

use App\Http\Requests\RemoveFileRequest;
use Illuminate\Support\Facades\Storage;
use App\Models\PostModel;
use App\Models\DocumentModel;
use App\Models\JobApplicantModel;
use App\Models\BannerModel;
use App\Models\BenefitModel;
use App\Models\BodModel;
use App\Models\MenuItemModel;
use App\Models\MenuModel;
use App\Models\PageModel;

class FileUtilityController extends RBACController
{
    public function removeByPkFileId(RemoveFileRequest $request)
    {
        $request->validated();

        try {

            switch ($request->module) {

                case 'post':
                    $model = PostModel::find($request->id);
                    $allowedColumns = [
                        'featured_mobile_image',
                        'featured_desktop_image',
                        'video_url',
                    ];
                    break;

                case 'banner':
                    $model = BannerModel::find($request->id);
                    $allowedColumns = [
                        'image_desktop_url_en',
                        'image_mobile_url_en',
                        'image_desktop_url_my',
                        'image_mobile_url_my',
                        'image_desktop_url_ch',
                        'image_mobile_url_ch',
                    ];
                    break;

                case 'document':
                    $model = DocumentModel::find($request->id);
                    $allowedColumns = [
                        'file_path',
                        'featured_desktop_image',
                        'featured_mobile_image',
                    ];
                    break;

                case 'jobapplicant':
                    $model = JobApplicantModel::find($request->id);
                    $allowedColumns = [
                        'attached_files_url',
                    ];
                    break;

                case 'menu':
                    $model = MenuModel::find($request->id);
                    $allowedColumns = [
                        'icon_class_name',
                    ];
                    break;

                case 'menu_item':
                    $model = MenuItemModel::find($request->id);
                    $allowedColumns = [
                        'icon_class_name',
                    ];
                    break;

                case 'pages':
                    $model = PageModel::find($request->id);
                    $allowedColumns = [
                        'featured_mobile_image_left',
                        'featured_mobile_image_right',
                        'featured_desktop_image_left',
                        'featured_desktop_image_right',
                        'video_url',
                    ];
                    break;

                case 'benefits':
                    $model = BenefitModel::find($request->id);
                    $allowedColumns = [
                        'icon_path_url',
                    ];
                    break;
                case 'bods':
                    $model = BodModel::find($request->id);
                    $allowedColumns = [
                        'profile_url',
                    ];
                    break;

                default:
                    return response()->json(['status' => false,'message' => 'Invalid module.'], 400);
            }

            if (!$model) {
                return response()->json([ 'status' => false,'message' => 'Record not found.'], 404);
            }

            if (!in_array($request->column, $allowedColumns)) {
                return response()->json(['status' => false,'message' => 'Invalid column.'], 400);
            }

            $path = $model->{$request->column};

            if (!$path) {
                return response()->json(['status' => false, 'message' => 'File not found.'], 404);
            }

            if (Storage::disk('public')->exists($path)) {
                Storage::disk('public')->delete($path);
            }

            $model->{$request->column} = null;

            if ($request->module === 'document' && $request->column === 'file_path') 
            {
                $model->file_size = null;
            }

            if ($request->module === 'banner' && in_array($request->column, ['image_desktop_url_en','image_mobile_url_en','image_desktop_url_my','image_mobile_url_my','image_desktop_url_ch','image_mobile_url_ch'])) 
            {
                // After removing one column, check if ALL desktop images are empty
                $desktopExists =$model->image_desktop_url_en || $model->image_desktop_url_my || $model->image_desktop_url_ch;

                $mobileExists = $model->image_mobile_url_en || $model->image_mobile_url_my ||  $model->image_mobile_url_ch;

                // If no desktop images  remove desktop size
                if (!$desktopExists) {
                    $model->image_desktop_size = null;
                }

                // If no mobile images  remove mobile size
                if (!$mobileExists) {
                    $model->image_mobile_size = null;
                }
            }

            $model->save();
            return response()->json([ 'status' => true,'message' => 'File removed successfully.']);

        } catch (\Exception $e) {

            return response()->json([
                'status' => false,
                'message' => $e->getMessage()
            ], 500);
        }
    }
}