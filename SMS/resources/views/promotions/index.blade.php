@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col ps-4">
                        <p class="display-6 mb-3 mt-2 fw-bold" style="font-size: 20px">
                            @lang('localizationKeys.PromotionClassSection')
                        </p>
                        <div class="mb-4 mt-4">
                            <form action="{{route('promotions.list')}}" method="GET">
                                <div class="row">
                                    <label class="mb-2">@lang('localizationkeys.Choose') </label>
                                    <div class="col-3">
                                        <select class="form-select" name="class_id" required>
                                            @isset($previousSessionClasses)
                                                <option selected disabled>Please select a class</option>
                                                @foreach ($previousSessionClasses as $school_class)
                                                    <option value="{{$school_class->schoolClass->id}}" {{ request('class_id') == $school_class->schoolClass->id ? 'selected' : '' }}>
                                                        {{$school_class->schoolClass->class_name}}
                                                    </option>
                                                @endforeach
                                            @endisset
                                        </select>
                                    </div>
                                    <div class="col">
                                        <button type="submit"
                                            class="btn btn-primary">@lang('localizationkeys.Search')</button>
                                    </div>
                                </div>
                            </form>
                            <table class="table mt-4">
                                <thead>
                                    <tr>
                                        <th scope="col">@lang('localizationkeys.Section')</th>
                                        <th scope="col">@lang('localizationkeys.PromotionStatus')</th>
                                        <th scope="col">@lang('localizationkeys.Actions')</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @isset($previousSessionSections)
                                        @foreach ($previousSessionSections as $previousSessionSection)
                                                                <tr>
                                                                    <td>{{$previousSessionSection->section->section_name}}</td>
                                                                    <td>
                                                                        {{ ($currentSessionSectionsCounts > 0)
                                                                            ? __('localizationkeys.Promoted')
                                                                            : __('localizationkeys.NotPromoted') 
                                                                                    }}
                                                                    </td>
                                                                    <td>
                                                                        @if ($currentSessionSectionsCounts > 0)
                                                                            No action needed
                                                                        @else
                                                                            <div class="btn-group" role="group">

                                                                                {{-- Promote --}}
                                                                                <a href="{{ route('promotions.create', [
                                                                                    'previousSessionId' => $previousSessionId,
                                                                                    'previous_section_id' => $previousSessionSection->section->id,
                                                                                    'previous_class_id' => $class_id,
                                                                                    'mode' => 'promote'
                                                                                ]) }}"
                                                                                class="btn btn-sm btn-outline-primary me-2">
                                                                                    <i class="bi bi-sort-numeric-up-alt"></i>
                                                                                    @lang('localizationkeys.Promote')
                                                                                </a>

                                                                                {{-- Generate Certificate --}}
                                                                                <a href="{{ route('promotions.create', [
                                                                                    'previousSessionId' => $previousSessionId,
                                                                                    'previous_section_id' => $previousSessionSection->section->id,
                                                                                    'previous_class_id' => $class_id,
                                                                                    'mode' => 'certificate'
                                                                                ]) }}"
                                                                                class="btn btn-sm btn-outline-success">
                                                                                    <i class="bi bi-file-earmark-text"></i>
                                                                                    @lang('localizationkeys.GenerateCertificates')
                                                                                </a>

                                                                            </div>
                                                                        @endif
                                                                    </td>
                                                                </tr>
                                        @endforeach
                                    @endisset
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
@endsection