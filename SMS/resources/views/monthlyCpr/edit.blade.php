@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <h4 class="my-4">@lang('localizationkeys.EditMonthly5C')</h4>

                @if ($errors->any())
                    <div class="alert alert-danger">
                        <ul class="mb-0">
                            @foreach ($errors->all() as $error)
                                <li>{{ $error }}</li>
                            @endforeach
                        </ul>
                    </div>
                @endif
 
           
               <form action="{{ route('monthly-cpr.update', $cpr->id) }}" method="POST">
                    @csrf
                    @method('PUT')
                <div class="bg-white-10 p-4 rounded-3 shadow-sm row mx-auto">
                    <div class="col-md-6 mt-3">
                        <label class="form-label">@lang('localizationkeys.Students')</label>
                        <input type="text" class="form-control"
                            value="{{ $cpr->student->first_name }}" disabled>
                    </div>

                    <div class="col-md-6 mt-3">
                        <label class="form-label">@lang('localizationkeys.Class')</label>
                        <input type="text" class="form-control" value="{{ $cpr->class->class_name ?? 'N/A' }}" disabled>
                    </div>

                    <div class="col-md-6 mt-3">
                        <label class="form-label">@lang('localizationkeys.5CsType')</label>
                        <input type="text" class="form-control" value="{{ $cpr->criteria->criteria_name ?? 'N/A' }}"
                            disabled>
                    </div>

                    <div class="col-md-6 mt-3">
                        <label for="grade" class="form-label">@lang('localizationkeys.Grade')</label>
                        <select name="grade" id="grade" class="form-select" required>
                            @foreach(['A', 'B', 'C', 'D'] as $g)
                                <option value="{{ $g }}" {{ old('grade', $cpr->grade) == $g ? 'selected' : '' }}>
                                    {{ $g }}
                                </option>
                            @endforeach
                        </select>
                    </div>

                    <div class="col-md-6 mt-3">
                        <label for="notes" class="form-label">@lang('localizationkeys.Note')</label>
                        <textarea name="notes" id="notes" rows="3"
                            class="form-control">{{ old('notes', $cpr->notes) }}</textarea>
                              <div class="col-md-6 mt-3">
                    <button type="submit" class="btn btn-outline-primary">
                       @lang('localizationkeys.Update')</button>
                    <a href="{{ route('monthly-cpr.index') }}"
                        class="btn btn-outline-danger">
                        @lang('localizationkeys.Cancel')
                    </a>
                    </div>                          
                    </div>                  
                    </div>
                </form>
                
            </div>
        </div>
    </div>
@endsection