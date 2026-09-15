@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
            <h4 class="my-4">@lang('localizationkeys.EditQuarterlyCpr')</h4>
            <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
            @if ($errors->any())
                <div class="alert alert-danger">
                    <ul class="mb-0">
                        @foreach ($errors->all() as $error)
                            <li>{{ $error }}</li>
                        @endforeach
                    </ul>
                </div>
            @endif
            <form action="{{ route('quarly-cpr.update', $cpr->id) }}" method="POST">
                @csrf
                @method('PUT')
                <div class="mb-3">
                    <label class="form-label">@lang('localizationkeys.Students')</label>
                    <input type="text" class="form-control" value="{{ $cpr->student->first_name }}" disabled>
                </div>

                <div class="mb-3">
                    <label class="form-label">@lang('localizationkeys.Class')</label>
                    <input type="text" class="form-control" value="{{ $cpr->class->class_name ?? 'N/A' }}" disabled>
                </div>

                <div class="mb-3">
                    <label class="form-label">@lang('localizationkeys.Subjects')</label>
                    <input type="text" class="form-control" value="{{ $cpr->course->course_name ?? 'N/A' }}" disabled>
                </div>

                <!-- Chapter End Type -->
                <div class="mb-3">
                    <label for="chapter_end_type_id" class="form-label">@lang('localizationkeys.ChapterEndType')</label>
                    <select name="chapter_end_type_id" id="chapter_end_type_id" class="form-select" required>
                        @foreach($chapterEndTypes as $type)
                            <option value="{{ $type->id }}" 
                                {{ old('chapter_end_type_id', $cpr->chapter_end_type_id) == $type->id ? 'selected' : '' }}>
                                {{ $type->chapter_end_name }}
                            </option>
                        @endforeach
                    </select>
                </div>

                <div class="mb-3">
                    <label for="grade" class="form-label">@lang('localizationkeys.Grade')</label>
                    <select name="grade" id="grade" class="form-select" required>
                        <option value="">@lang('localizationkeys.SelectGrade')</option>

                        @foreach($gradingRules as $rule)
                            <option value="{{ $rule->grade }}"
                                {{ old('grade', $cpr->grade) == $rule->grade ? 'selected' : '' }}>
                                {{ $rule->grade }}
                            </option>
                        @endforeach

                    </select>
                </div>

                <div class="mb-3">
                    <label for="notes" class="form-label">@lang('localizationkeys.Note')</label>
                    <textarea name="notes" id="notes" rows="3" class="form-control">{{ old('notes', $cpr->notes) }}</textarea>
                </div>

                <button type="submit" class="btn btn-outline-primary">
                    @lang('localizationkeys.Update')</button>
                <a href="{{ route('quarly-cpr.index') }}" class="btn btn-outline-danger">
                   @lang('localizationkeys.Cancel')</a>
            </form>
            </div>
        </div>
    </div>
</div>
@endsection
