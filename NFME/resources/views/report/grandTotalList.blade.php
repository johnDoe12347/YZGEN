@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')

            <div class="col-lg-10">
                <div class="mt-3">
                    @if (session('status'))
                        <div class="alert alert-success alert-dismissible fade show" role="alert">
                            {{ session('status') }}
                            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                        </div>
                    @endif
                    {{-- Header --}}
                    <div class="d-flex justify-content-between align-items-center">
                        <p class="fw-bold" style="font-size: 20px;">
                            @lang('localizationkeys.GrandTotal')
                            {{-- (@lang('localizationkeys.Total')
                            {{ \App\Helpers\NumberHelper::formatByLocale($grands->total())}}
                            @lang('localizationkeys.TotalCamp')) --}}
                        </p>
                    </div>

                    {{-- Filter --}}
                    <form action="{{ route('grandtotal') }}" method="GET" class="row g-2 mb-2 align-items-end">

                        <div class="row g-2 align-items-center">
                                        {{-- Organization --}}
                                        <div class="col-6 col-md-2">
                                            <select class="form-select my-form-control" name="school_organization" id="schoolOrgFilter" style="font-size:12px" onchange="this.form.submit()">
                                                <option value="">အဖွဲ့အစည်းအားလုံး</option>
                                                <option value="ဦးစီးဌာန"
                                                    {{ request('school_organization') == 'ဦးစီးဌာန' ? 'selected' : '' }}>
                                                    ဦးစီးဌာန
                                                </option>
                                                <option value="တိုင်းဒေသကြီးအစိုးရ"
                                                    {{ request('school_organization') == 'တိုင်းဒေသကြီးအစိုးရ' ? 'selected' : '' }}>
                                                    တိုင်းဒေသကြီးအစိုးရ
                                                </option>
                                                <option value="ကိုယ်ထူကိုယ်ထ"
                                                    {{ request('school_organization') == 'ကိုယ်ထူကိုယ်ထ' ? 'selected' : '' }}>
                                                    ကိုယ်ထူကိုယ်ထ
                                                </option>
                                            </select>
                                        </div>
                                        <div class="col-6 col-md-2 position-relative">
                                                <input type="month" name="month"  value="{{ request('month', date('Y-m')) }}"class="my-form-control datepicker pe-6"  placeholder="Select Month"
                                                onchange="this.form.submit()">
                                        </div>
                                        
                                        <div class="col-12 col-md-6 ">
                                            {{-- <button class="btn btn-primary btn-sm normal-btn" style="width:110px">
                                                @lang('localizationkeys.Search')
                                            </button> --}}
                                            <a href="{{ route('grandtotal.print', request()->query()) }}"
                                            class="btn btn-primary btn-sm normal-btn" style="width:110px"
                                            target="_blank">
                                                @lang('localizationkeys.Print')
                                            </a>
                                            <a href="{{ route('grandtotal.excel', request()->all()) }}" target="_blank"
                                            class="btn btn-sm btn-primary normal-btn" style="width:110px">
                                            @lang('localizationkeys.ExportToExcel')
                                            </a>
                                        </div>
                                    </div>

                    </form>
                    {{-- Table --}}
                    <div class="card">
                        <div class="card-body table-responsive">
                            <table class="table table-bordered">
                                <thead>
                                    <tr>
                                        <th>စဉ်</th>
                                        <th>တိုင်းဒေသကြီး / ပြည်နယ်</th>
                                        <th>ခရိုင်</th>
                                        <th>မြို့နယ်</th>
                                        <th>စခန်း</th>
                                        <th>ပထမဆင့်ကျောင်းသား</th>
                                        <th>ဒုတိယဆင့်ကျောင်းသား</th>
                                        <th>တတိယဆင့်ကျောင်းသား</th>
                                        <th>အဖွဲ့အစည်း</th>
                                    </tr>
                                </thead>

                                <tbody>
                                @php $no = ($grands->currentPage() - 1) * $grands->perPage() + 1; @endphp

                                @forelse($grands as $row)
                                    <tr>
                                        <td>{{ $no++ }}</td>
                                        <td>{{ $row->region_name }}</td>
                                        <td>{{ $row->distinct_name }}</td>
                                        <td>{{ $row->township_name }}</td>
                                        <td>{{ $row->camp_name }}</td>
                                        <td>{{ $row->level1_count }}</td>
                                        <td>{{ $row->level2_count }}</td>
                                        <td>{{ $row->level3_count }}</td>
                                        <td>{{ $row->school_organization }}</td>
                                    </tr>
                                @empty
                                    <tr>
                                        <td colspan="9" class="text-center">No Data Found</td>
                                    </tr>
                                @endforelse
                            </tbody>
                            </table>
                        </div>

                        {{-- Pagination --}}
                        <div class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center ">
                            {{ $grands->links() }}
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>

@endsection