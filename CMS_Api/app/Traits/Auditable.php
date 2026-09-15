<?php

namespace App\Traits;

use Illuminate\Support\Facades\Auth;

/**
 * @mixin \Illuminate\Database\Eloquent\Model
 */
trait Auditable
{
    public static function bootAuditable()
    {
        static::creating(function ($model) {

            if (auth()->check()) {
                $model->created_by = auth()->id() ?? 0;
            }
        });

        static::updating(function ($model) {

            if (auth()->check()) {
                $model->updated_by = auth()->id() ?? 0;
            }

            /**
             * IMPORTANT:
             * catch manual delete (is_delete = 1)
             */
            if (auth()->check() && $model->isDirty('is_delete') && $model->is_delete == 1) {
                $model->deleted_by = auth()->id() ?? 0;
            }
        });
    }
}